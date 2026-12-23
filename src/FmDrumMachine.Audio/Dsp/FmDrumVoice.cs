using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Audio.Dsp;

public sealed class FmDrumVoice
{
    public const double SampleRate = 44100.0;
    private const double TwoPi = Math.PI * 2.0;

    // Metallic FM cluster ratios for Hi-Hats (classic 808/DX/Digitone inharmonic ratios)
    private static readonly double[] MetallicRatios = [1.0, 1.342, 1.618, 2.053, 2.667, 3.314];

    private double _carrierPhase;
    private double _modPhase;
    private double _prevMod;
    private readonly double[] _metalPhases = new double[6];

    private double _ampEnv;
    private double _fmEnv;
    private double _pitchEnv;
    private double _velocity;
    private double _elapsedMs;
    private bool _isActive;
    private bool _isChoking;

    // Simple deterministic PRNG for noise (allocation-free)
    private uint _noiseState = 0x12345678u;

    // Resonant State-Variable Filter (SVF) state
    private double _svfLow;
    private double _svfBand;

    // Sample playback cursor
    private double _samplePos;
    private bool _sampleActive;
    private volatile SampleBuffer? _sampleBuffer;

    public SampleBuffer? SampleBuffer => _sampleBuffer;

    public void SetSample(SampleBuffer? buffer)
    {
        _sampleBuffer = buffer;
    }

    public void Trigger(double velocity, DrumVoiceParams p)
    {
        _velocity = Math.Clamp(velocity, 0.0, 1.0);
        _ampEnv = 1.0;
        _fmEnv = 1.0;
        _pitchEnv = 1.0;
        _elapsedMs = 0.0;
        _isActive = true;
        _isChoking = false;
        _prevMod = 0.0;

        // Reset phases on punchy tonal drums for rock-solid consistent transients
        if (p.TrackType is DrumTrackType.Kick or DrumTrackType.LowTom or DrumTrackType.HighTom or DrumTrackType.Rim or DrumTrackType.FmPerc)
        {
            _carrierPhase = 0.0;
            _modPhase = 0.0;
        }

        _samplePos = 0.0;
        _sampleActive = _sampleBuffer is { Samples.Length: > 0 };
    }

    public void TriggerChoke()
    {
        if (_isActive)
        {
            _isChoking = true;
        }
    }

    public double NextSample(DrumVoiceParams p)
    {
        if (!_isActive && !_sampleActive)
        {
            return 0.0;
        }

        double fmOut = 0.0;
        if (_isActive && p.SourceMode != VoiceSourceMode.Sample)
        {
            fmOut = RenderFmSample(p);
        }

        double smpOut = 0.0;
        var buf = _sampleBuffer;
        if (_sampleActive && buf != null && p.SourceMode != VoiceSourceMode.FmSynth)
        {
            smpOut = RenderSampleBuffer(buf, p);
        }

        double combined = p.SourceMode switch
        {
            VoiceSourceMode.FmSynth => fmOut,
            VoiceSourceMode.Sample => buf != null ? smpOut : fmOut,
            VoiceSourceMode.Hybrid => buf != null
                ? fmOut * (1.0 - p.SampleMix) + smpOut * p.SampleMix
                : fmOut,
            _ => fmOut
        };

        // Drive / soft-clip saturation for modern techno punch
        if (p.Drive > 0.001)
        {
            double gain = 1.0 + p.Drive * 6.5;
            combined = Math.Tanh(combined * gain) / Math.Tanh(gain * 0.82 + 0.18);
        }

        return combined * _velocity * p.Level;
    }

    private double RenderFmSample(DrumVoiceParams p)
    {
        double dtMs = 1000.0 / SampleRate;
        _elapsedMs += dtMs;

        // Exponential envelope decays
        double decayMs = _isChoking ? 5.5 : Math.Max(8.0, p.DecayMs);
        double ampCoeff = Math.Exp(-dtMs / (decayMs * 0.36));
        double fmCoeff = Math.Exp(-dtMs / (Math.Max(4.0, p.FmDecayMs) * 0.34));
        double pitchCoeff = Math.Exp(-dtMs / (Math.Max(2.5, p.PitchEnvDecayMs) * 0.30));

        double pitchMult = Math.Pow(2.0, (p.PitchEnvAmount * _pitchEnv) / 12.0);
        double freq = Math.Clamp(p.PitchHz * pitchMult, 20.0, 16000.0);

        double toneSig;
        if (p.TrackType is DrumTrackType.ClosedHat or DrumTrackType.OpenHat)
        {
            // 6-oscillator inharmonic FM metallic cluster with feedback shimmer
            double cluster = 0.0;
            double modAmt = p.FmDepth * _fmEnv * 0.90;
            for (int i = 0; i < MetallicRatios.Length; i++)
            {
                double f = Math.Clamp(freq * MetallicRatios[i] * (0.72 + p.FmRatio * 0.28), 90.0, 18000.0);
                _metalPhases[i] += TwoPi * f / SampleRate;
                if (_metalPhases[i] > TwoPi) _metalPhases[i] -= TwoPi;
                double mod = Math.Sin(_metalPhases[i] * 1.4142 + 0.35 * _prevMod);
                cluster += Math.Sin(_metalPhases[i] + modAmt * mod);
            }
            toneSig = cluster / MetallicRatios.Length;
            _prevMod = toneSig;
        }
        else
        {
            // 2-op FM synthesis core with modulator self-feedback (DX/Digitone sci-fi edge)
            double modFreq = Math.Clamp(freq * p.FmRatio, 10.0, 18000.0);
            _carrierPhase += TwoPi * freq / SampleRate;
            _modPhase += TwoPi * modFreq / SampleRate;
            if (_carrierPhase > TwoPi) _carrierPhase -= TwoPi;
            if (_modPhase > TwoPi) _modPhase -= TwoPi;

            double feedback = p.TrackType switch
            {
                DrumTrackType.Kick => 0.18 + p.Drive * 0.25,
                DrumTrackType.FmPerc or DrumTrackType.Cowbell => 0.42 + p.Drive * 0.38,
                DrumTrackType.Snare or DrumTrackType.Rim => 0.35 + p.Drive * 0.30,
                _ => 0.22 + p.Drive * 0.25
            };

            double modulator = Math.Sin(_modPhase + feedback * _prevMod);
            _prevMod = modulator;

            double modIndex = p.FmDepth * _fmEnv;
            toneSig = Math.Sin(_carrierPhase + modIndex * modulator);

            // Crisp sub + transient click for futuristic Techno Kick
            if (p.TrackType == DrumTrackType.Kick)
            {
                double subSine = Math.Sin(_carrierPhase) * 0.32;
                toneSig = toneSig * 0.78 + subSine;

                if (_elapsedMs < 4.0)
                {
                    double clickEnv = 1.0 - (_elapsedMs / 4.0);
                    toneSig += Math.Sin(_carrierPhase * 4.5 + 1.2 * modulator) * 0.32 * clickEnv * clickEnv;
                }
            }
        }

        // White noise layer
        double noise = NextWhiteNoise();

        // Clap multi-burst shaping
        double envShape = _ampEnv;
        if (p.TrackType == DrumTrackType.Clap && !_isChoking)
        {
            if (_elapsedMs < 34.0)
            {
                double burst = (_elapsedMs % 10.5) / 10.5;
                envShape = Math.Pow(1.0 - burst, 2.0) * 0.95 + 0.18;
            }
        }

        double sig = toneSig * (1.0 - p.NoiseMix * 0.82) + noise * p.NoiseMix;

        // Resonant State-Variable Filter (SVF) for cybernetic sheen
        sig = ApplyResonantFilter(sig, p);

        sig *= envShape;

        _ampEnv *= ampCoeff;
        _fmEnv *= fmCoeff;
        _pitchEnv *= pitchCoeff;

        if (_ampEnv < 0.0004)
        {
            _isActive = false;
            _ampEnv = 0.0;
        }

        return sig;
    }

    private double RenderSampleBuffer(SampleBuffer buf, DrumVoiceParams p)
    {
        if (_isChoking)
        {
            _ampEnv *= Math.Exp(-1000.0 / (SampleRate * 2.0));
            if (_ampEnv < 0.001)
            {
                _sampleActive = false;
                return 0.0;
            }
        }

        int idx = (int)_samplePos;
        if (idx >= buf.Samples.Length - 1)
        {
            _sampleActive = false;
            return 0.0;
        }

        double frac = _samplePos - idx;
        double s = buf.Samples[idx] * (1.0 - frac) + buf.Samples[idx + 1] * frac;

        double refPitch = p.TrackType switch
        {
            DrumTrackType.Kick => 50.0,
            DrumTrackType.LowTom => 90.0,
            DrumTrackType.HighTom => 170.0,
            DrumTrackType.Snare => 190.0,
            _ => 440.0
        };
        double rate = Math.Clamp(p.PitchHz / refPitch, 0.25, 4.0);
        _samplePos += rate;

        return _isChoking ? s * _ampEnv : s;
    }

    private double ApplyResonantFilter(double input, DrumVoiceParams p)
    {
        double norm = Math.Clamp(p.FilterCutoff, 0.04, 0.96);

        // Compute stable Chamberlin SVF coefficient f = 2 * sin(pi * fc / fs), clamped for stability
        double cutoffHz = p.TrackType switch
        {
            DrumTrackType.ClosedHat or DrumTrackType.OpenHat => 1800.0 + norm * 7200.0,
            DrumTrackType.Clap => 700.0 + norm * 3200.0,
            DrumTrackType.Kick => 180.0 * Math.Pow(65.0, norm),
            _ => 260.0 * Math.Pow(52.0, norm)
        };
        double f = Math.Clamp(2.0 * Math.Sin(Math.PI * Math.Min(cutoffHz, 12500.0) / SampleRate), 0.01, 1.15);

        // Gentle musical resonance (q = 1 / Q; lower q = more resonant)
        double q = p.TrackType switch
        {
            DrumTrackType.FmPerc or DrumTrackType.Rim or DrumTrackType.Cowbell => 0.58,
            DrumTrackType.Clap => 0.65,
            DrumTrackType.Kick => 0.88,
            _ => 0.78
        };

        // 2x oversampled SVF step for rock-solid stability at high cutoffs
        double high = 0.0;
        for (int os = 0; os < 2; os++)
        {
            double fHalf = f * 0.5;
            high = input - _svfLow - q * _svfBand;
            _svfBand = Math.Clamp(_svfBand + fHalf * high, -4.0, 4.0);
            _svfLow = Math.Clamp(_svfLow + fHalf * _svfBand, -4.0, 4.0);
        }

        return p.TrackType switch
        {
            DrumTrackType.ClosedHat or DrumTrackType.OpenHat => high * 0.95,
            DrumTrackType.Clap => _svfBand * 1.15 + high * 0.25,
            _ => _svfLow
        };
    }

    private double NextWhiteNoise()
    {
        uint x = _noiseState;
        x ^= x << 13;
        x ^= x >> 17;
        x ^= x << 5;
        _noiseState = x;
        return (x / (double)uint.MaxValue) * 2.0 - 1.0;
    }

    public static float[] RenderPreviewWaveform(DrumVoiceParams p, SampleBuffer? sample, int lengthSamples = 8820)
    {
        var voice = new FmDrumVoice();
        voice.SetSample(sample);
        voice.Trigger(0.95, p);

        var output = new float[lengthSamples];
        for (int i = 0; i < lengthSamples; i++)
        {
            output[i] = (float)Math.Clamp(voice.NextSample(p), -1.0, 1.0);
        }
        return output;
    }
}
