using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Audio.Dsp;

public sealed class FmDrumVoice
{
    public const double SampleRate = 44100.0;
    private const double TwoPi = Math.PI * 2.0;

    // Metallic FM cluster ratios for Hi-Hats (classic 808/DX inharmonic ratios)
    private static readonly double[] MetallicRatios = [1.0, 1.342, 1.618, 2.053, 2.667, 3.314];

    private double _carrierPhase;
    private double _modPhase;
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

    // Filter state
    private double _lpState;
    private double _hpState;
    private double _prevIn;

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

        // Reset phases on kick/toms/rim for consistent punchy transients
        if (p.TrackType is DrumTrackType.Kick or DrumTrackType.LowTom or DrumTrackType.HighTom or DrumTrackType.Rim)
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

        // Drive / soft-clip saturation
        if (p.Drive > 0.001)
        {
            double gain = 1.0 + p.Drive * 5.5;
            combined = Math.Tanh(combined * gain) / Math.Tanh(gain * 0.85 + 0.15);
        }

        return combined * _velocity * p.Level;
    }

    private double RenderFmSample(DrumVoiceParams p)
    {
        double dtMs = 1000.0 / SampleRate;
        _elapsedMs += dtMs;

        // Envelope decays
        double decayMs = _isChoking ? 6.0 : Math.Max(8.0, p.DecayMs);
        double ampCoeff = Math.Exp(-dtMs / (decayMs * 0.35));
        double fmCoeff = Math.Exp(-dtMs / (Math.Max(4.0, p.FmDecayMs) * 0.35));
        double pitchCoeff = Math.Exp(-dtMs / (Math.Max(3.0, p.PitchEnvDecayMs) * 0.35));

        double pitchMult = Math.Pow(2.0, (p.PitchEnvAmount * _pitchEnv) / 12.0);
        double freq = Math.Clamp(p.PitchHz * pitchMult, 20.0, 16000.0);

        double toneSig;
        if (p.TrackType is DrumTrackType.ClosedHat or DrumTrackType.OpenHat)
        {
            // 6-oscillator inharmonic FM metallic cluster
            double cluster = 0.0;
            double modAmt = p.FmDepth * _fmEnv * 0.85;
            for (int i = 0; i < MetallicRatios.Length; i++)
            {
                double f = Math.Clamp(freq * MetallicRatios[i] * (0.7 + p.FmRatio * 0.25), 80.0, 18000.0);
                _metalPhases[i] += TwoPi * f / SampleRate;
                if (_metalPhases[i] > TwoPi) _metalPhases[i] -= TwoPi;
                double mod = Math.Sin(_metalPhases[i] * 1.414);
                cluster += Math.Sin(_metalPhases[i] + modAmt * mod);
            }
            toneSig = cluster / MetallicRatios.Length;
        }
        else
        {
            // 2-op FM synthesis core
            double modFreq = Math.Clamp(freq * p.FmRatio, 10.0, 18000.0);
            _carrierPhase += TwoPi * freq / SampleRate;
            _modPhase += TwoPi * modFreq / SampleRate;
            if (_carrierPhase > TwoPi) _carrierPhase -= TwoPi;
            if (_modPhase > TwoPi) _modPhase -= TwoPi;

            double modIndex = p.FmDepth * _fmEnv;
            double modulator = Math.Sin(_modPhase);
            toneSig = Math.Sin(_carrierPhase + modIndex * modulator);

            // Add subtle click transient for Kick / Rim
            if (p.TrackType == DrumTrackType.Kick && _elapsedMs < 3.5)
            {
                double clickEnv = 1.0 - (_elapsedMs / 3.5);
                toneSig += Math.Sin(_carrierPhase * 3.0) * 0.25 * clickEnv;
            }
        }

        // White noise layer
        double noise = NextWhiteNoise();

        // Clap multi-burst shaping
        double envShape = _ampEnv;
        if (p.TrackType == DrumTrackType.Clap && !_isChoking)
        {
            if (_elapsedMs < 36.0)
            {
                double burst = (_elapsedMs % 11.5) / 11.5;
                envShape = Math.Pow(1.0 - burst, 1.8) * 0.95 + 0.15;
            }
        }

        double sig = toneSig * (1.0 - p.NoiseMix * 0.85) + noise * p.NoiseMix;

        // Tone filter: High-pass for hats/claps, Low-pass for kicks/toms/perc
        sig = ApplyToneFilter(sig, p);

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

        // Pitch knob gently tunes sample playback speed around a track-appropriate reference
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

    private double ApplyToneFilter(double input, DrumVoiceParams p)
    {
        double norm = Math.Clamp(p.FilterCutoff, 0.02, 0.99);
        if (p.TrackType is DrumTrackType.ClosedHat or DrumTrackType.OpenHat)
        {
            // High-pass filter (higher cutoff = brighter/thinner)
            double rc = 1.0 / (TwoPi * (1200.0 + norm * 7500.0));
            double dt = 1.0 / SampleRate;
            double alpha = rc / (rc + dt);
            _hpState = alpha * (_hpState + input - _prevIn);
            _prevIn = input;
            return _hpState;
        }
        else if (p.TrackType == DrumTrackType.Clap)
        {
            // Band-pass approximation
            double hpAlpha = 0.88;
            _hpState = hpAlpha * (_hpState + input - _prevIn);
            _prevIn = input;
            double lpAlpha = 0.15 + norm * 0.75;
            _lpState += lpAlpha * (_hpState - _lpState);
            return _lpState * 1.4;
        }
        else
        {
            // Smooth one-pole low-pass
            double cutoffHz = 250.0 * Math.Pow(70.0, norm); // ~250 Hz to 17.5 kHz
            double alpha = 1.0 - Math.Exp(-TwoPi * cutoffHz / SampleRate);
            _lpState += alpha * (input - _lpState);
            return _lpState;
        }
    }

    private double NextWhiteNoise()
    {
        // Xorshift32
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
