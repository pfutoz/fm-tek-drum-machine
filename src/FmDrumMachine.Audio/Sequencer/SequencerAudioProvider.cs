using System.Collections.Concurrent;
using FmDrumMachine.Audio.Dsp;
using FmDrumMachine.Audio.Dx7;
using FmDrumMachine.Core.Models;
using NAudio.Wave;

namespace FmDrumMachine.Audio.Sequencer;

public sealed class SequencerAudioProvider : ISampleProvider
{
    public const int SampleRate = 44100;
    public const int Channels = 2;

    private readonly Dx7Voice[] _voices = new Dx7Voice[DrumTrackInfo.TrackCount];
    private readonly ConcurrentQueue<(int Track, double Velocity)> _manualTriggers = new();
    private readonly int[] _pendingSubSteps = new int[DrumTrackInfo.TrackCount];
    private readonly double[] _subStepIntervalSamples = new double[DrumTrackInfo.TrackCount];
    private readonly double[] _subStepCountdown = new double[DrumTrackInfo.TrackCount];
    private readonly double[] _subStepVelocity = new double[DrumTrackInfo.TrackCount];
    private readonly long[] _trackFlashCounter = new long[DrumTrackInfo.TrackCount];

    private readonly Random _probRng;
    private readonly object _stateLock = new();

    private DrumKit _kit;
    private DrumPattern _pattern;

    private volatile bool _isPlaying;
    private volatile int _currentStep = -1;
    private double _samplesUntilNextStep;
    private int _nextStepIndex;
    private double _kickEnvFollower;
    private double _masterVolume = 0.85;

    public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(SampleRate, Channels);

    public bool IsPlaying => _isPlaying;
    public int CurrentStep => _currentStep;

    public double MasterVolume
    {
        get => _masterVolume;
        set => _masterVolume = Math.Clamp(value, 0.0, 1.5);
    }

    public SequencerAudioProvider(DrumKit kit, DrumPattern pattern, int? randomSeed = null)
    {
        _kit = kit;
        _pattern = pattern;
        _probRng = randomSeed.HasValue ? new Random(randomSeed.Value) : new Random();

        for (int i = 0; i < _voices.Length; i++)
        {
            _voices[i] = new Dx7Voice();
        }
    }

    public void SetKit(DrumKit kit)
    {
        lock (_stateLock)
        {
            _kit = kit;
        }
    }

    public void SetPattern(DrumPattern pattern)
    {
        lock (_stateLock)
        {
            _pattern = pattern;
            if (_nextStepIndex >= pattern.StepCount)
            {
                _nextStepIndex = 0;
            }
        }
    }

    public void SetVoiceSample(int trackIndex, SampleBuffer? buffer)
    {
        if (trackIndex >= 0 && trackIndex < _voices.Length)
        {
            _voices[trackIndex].SetSample(buffer);
        }
    }

    public SampleBuffer? GetVoiceSample(int trackIndex)
    {
        return trackIndex >= 0 && trackIndex < _voices.Length ? _voices[trackIndex].SampleBuffer : null;
    }

    public void TriggerManual(int trackIndex, double velocity = 0.95)
    {
        if (trackIndex >= 0 && trackIndex < _voices.Length)
        {
            _manualTriggers.Enqueue((trackIndex, velocity));
        }
    }

    public long GetTrackFlashCounter(int trackIndex)
    {
        return Volatile.Read(ref _trackFlashCounter[trackIndex]);
    }

    public void Start()
    {
        lock (_stateLock)
        {
            _nextStepIndex = 0;
            _samplesUntilNextStep = 0.0;
            _currentStep = -1;
            Array.Clear(_pendingSubSteps);
            _isPlaying = true;
        }
    }

    public void Stop()
    {
        lock (_stateLock)
        {
            _isPlaying = false;
            _currentStep = -1;
            Array.Clear(_pendingSubSteps);
        }
    }

    public int Read(float[] buffer, int offset, int count) => Read(buffer.AsSpan(offset, count));

    public int Read(Span<float> buffer)
    {
        int count = buffer.Length;
        int frames = count / Channels;

        DrumKit kit;
        DrumPattern pattern;
        lock (_stateLock)
        {
            kit = _kit;
            pattern = _pattern;
        }

        // Process any manual pad triggers immediately
        while (_manualTriggers.TryDequeue(out var trig))
        {
            FireTrack(trig.Track, trig.Velocity, kit);
        }

        // Check if any track is soloed
        bool anySolo = false;
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            if (kit.Voices[t].IsSolo)
            {
                anySolo = true;
                break;
            }
        }

        double kickRelease = Math.Exp(-1000.0 / (SampleRate * 110.0)); // ~110ms sidechain release

        for (int frame = 0; frame < frames; frame++)
        {
            if (_isPlaying)
            {
                if (_samplesUntilNextStep <= 0.0)
                {
                    int step = _nextStepIndex;
                    _currentStep = step;

                    double stepDuration = ComputeStepDurationSamples(pattern.Bpm, pattern.SwingPercent, step);
                    TriggerStep(step, stepDuration, pattern, kit, anySolo);

                    _nextStepIndex = (step + 1) % Math.Clamp(pattern.StepCount, 1, DrumPattern.MaxSteps);
                    _samplesUntilNextStep += stepDuration;
                }
                _samplesUntilNextStep -= 1.0;

                // Handle sub-step rolls
                for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
                {
                    if (_pendingSubSteps[t] > 0)
                    {
                        _subStepCountdown[t] -= 1.0;
                        if (_subStepCountdown[t] <= 0.0)
                        {
                            FireTrack(t, _subStepVelocity[t], kit);
                            _pendingSubSteps[t]--;
                            _subStepCountdown[t] += _subStepIntervalSamples[t];
                        }
                    }
                }
            }

            // Render Kick first for sidechain ducking envelope
            double kickSample = _voices[0].NextSample(kit.Voices[0]);
            double absKick = Math.Abs(kickSample);
            if (absKick > _kickEnvFollower)
            {
                _kickEnvFollower = absKick;
            }
            else
            {
                _kickEnvFollower *= kickRelease;
            }

            double mixL = 0.0;
            double mixR = 0.0;

            for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
            {
                var vp = kit.Voices[t];
                double sample = t == 0 ? kickSample : _voices[t].NextSample(vp);

                if (vp.IsMuted || (anySolo && !vp.IsSolo))
                {
                    continue;
                }

                // Sidechain ducking triggered by Kick
                if (t != 0 && vp.DuckAmount > 0.001)
                {
                    double duckGain = Math.Clamp(1.0 - _kickEnvFollower * vp.DuckAmount * 1.45, 0.12, 1.0);
                    sample *= duckGain;
                }

                // Constant-power-ish pan
                double pan = Math.Clamp(vp.Pan, -1.0, 1.0);
                double gainL = Math.Cos((pan + 1.0) * Math.PI * 0.25);
                double gainR = Math.Sin((pan + 1.0) * Math.PI * 0.25);

                mixL += sample * gainL;
                mixR += sample * gainR;
            }

            // Master bus soft-clipper & volume
            double master = _masterVolume;
            float outL = (float)Math.Tanh(mixL * master * 0.85);
            float outR = (float)Math.Tanh(mixR * master * 0.85);

            int idx = frame * Channels;
            buffer[idx] = outL;
            buffer[idx + 1] = outR;
        }

        return count;
    }

    public static double ComputeStepDurationSamples(double bpm, double swingPercent, int stepIndex)
    {
        double clampedBpm = Math.Clamp(bpm, 40.0, 240.0);
        double baseSixteenth = SampleRate * 60.0 / clampedBpm / 4.0;
        double swingRatio = Math.Clamp(swingPercent, 0.0, 75.0) / 100.0 * 0.45;
        // Even steps (0, 2, 4...) are lengthened, odd steps (1, 3, 5...) are shortened so pairs sum to 2 * baseSixteenth
        return (stepIndex % 2 == 0)
            ? baseSixteenth * (1.0 + swingRatio)
            : baseSixteenth * (1.0 - swingRatio);
    }

    private void TriggerStep(int step, double stepDurationSamples, DrumPattern pattern, DrumKit kit, bool anySolo)
    {
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            var cell = pattern.Tracks[t][step];
            if (cell.Velocity <= 0)
            {
                continue;
            }

            var vp = kit.Voices[t];
            if (vp.IsMuted || (anySolo && !vp.IsSolo))
            {
                continue;
            }

            if (cell.Probability < 100 && _probRng.Next(100) >= cell.Probability)
            {
                continue;
            }

            double vel = cell.VelocityGain;
            FireTrack(t, vel, kit);

            int subSteps = Math.Clamp(cell.SubSteps, 1, 4);
            if (subSteps > 1)
            {
                double interval = stepDurationSamples / subSteps;
                _pendingSubSteps[t] = subSteps - 1;
                _subStepIntervalSamples[t] = interval;
                _subStepCountdown[t] = interval;
                _subStepVelocity[t] = vel * 0.88;
            }
            else
            {
                _pendingSubSteps[t] = 0;
            }
        }
    }

    private void FireTrack(int trackIndex, double velocity, DrumKit kit)
    {
        // Closed Hat chokes Open Hat
        if (trackIndex == (int)DrumTrackType.ClosedHat)
        {
            _voices[(int)DrumTrackType.OpenHat].TriggerChoke();
        }

        _voices[trackIndex].Trigger(velocity, kit.Voices[trackIndex]);
        Interlocked.Increment(ref _trackFlashCounter[trackIndex]);
    }
}
