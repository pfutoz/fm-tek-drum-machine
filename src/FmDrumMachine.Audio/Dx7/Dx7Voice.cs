using FmDrumMachine.Audio.Dsp;
using FmDrumMachine.Core.Dx7;
using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Audio.Dx7;

/// <summary>
/// Full 6-Operator Yamaha DX7 FM Synthesizer Voice (32 algorithms, 4-stage EGs,
/// Pitch EG, Ratio/Fixed Hz frequency modes, authentic 2-sample feedback loop, LFO)
/// with optional hybrid WAV sample layering.
/// </summary>
public sealed class Dx7Voice
{
    public const double SampleRate = 44100.0;
    private const double TwoPi = Math.PI * 2.0;
    private const double MaxModIndexRad = Math.PI * 4.0; // Authentic DX7 ~4*pi rad max modulation

    private readonly double[] _phases = new double[6];
    private readonly double[] _opOut = new double[6];
    private readonly Dx7Envelope[] _envs = new Dx7Envelope[6];
    private Dx7PitchEnvelope _pitchEnv;

    private double _fb1;
    private double _fb2;
    private double _lfoPhase;
    private double _velocity;
    private int _midiNote = 60;
    private int _gateSamplesRemaining;
    private bool _gateOpen;
    private bool _isActive;

    // Optional WAV sample playback state
    private double _samplePos;
    private bool _sampleActive;
    private bool _sampleChoking;
    private double _sampleChokeGain = 1.0;
    private volatile SampleBuffer? _sampleBuffer;

    public SampleBuffer? SampleBuffer => _sampleBuffer;

    public void SetSample(SampleBuffer? buffer) => _sampleBuffer = buffer;

    public void Trigger(double velocity, DrumVoiceParams vp)
    {
        _velocity = Math.Clamp(velocity, 0.0, 1.0);
        _midiNote = Math.Clamp(vp.TriggerMidiNote, 12, 108);
        _gateSamplesRemaining = Math.Max(64, (int)(Math.Clamp(vp.GateMs, 10.0, 4000.0) * SampleRate / 1000.0));
        _gateOpen = true;
        _isActive = true;
        _fb1 = 0.0;
        _fb2 = 0.0;

        var patch = vp.Dx7;
        for (int i = 0; i < 6; i++)
        {
            if (patch.OscKeySync != 0)
            {
                _phases[i] = 0.0;
            }
            _opOut[i] = 0.0;
            _envs[i].Trigger(patch.Operators[i], vp.EgSpeedScale);
        }
        _pitchEnv.Trigger(patch, vp.EgSpeedScale);

        if (patch.LfoSync != 0)
        {
            _lfoPhase = 0.0;
        }

        _samplePos = 0.0;
        _sampleChoking = false;
        _sampleChokeGain = 1.0;
        _sampleActive = _sampleBuffer is { Samples.Length: > 0 };
    }

    public void NoteOff()
    {
        if (!_gateOpen) return;
        _gateOpen = false;
        for (int i = 0; i < 6; i++) _envs[i].NoteOff();
        _pitchEnv.NoteOff();
    }

    public void TriggerChoke()
    {
        _gateOpen = false;
        for (int i = 0; i < 6; i++) _envs[i].ForceChoke();
        _sampleChoking = true;
    }

    public double NextSample(DrumVoiceParams vp)
    {
        if (!_isActive && !_sampleActive) return 0.0;

        if (_gateOpen)
        {
            _gateSamplesRemaining--;
            if (_gateSamplesRemaining <= 0)
            {
                NoteOff();
            }
        }

        double dxOut = 0.0;
        if (_isActive && vp.SourceMode != VoiceSourceMode.Sample)
        {
            dxOut = RenderDx7Sample(vp);
        }

        double smpOut = 0.0;
        var buf = _sampleBuffer;
        if (_sampleActive && buf != null && vp.SourceMode != VoiceSourceMode.FmSynth)
        {
            smpOut = RenderSampleBuffer(buf, vp);
        }

        double combined = vp.SourceMode switch
        {
            VoiceSourceMode.FmSynth => dxOut,
            VoiceSourceMode.Sample => buf != null ? smpOut : dxOut,
            VoiceSourceMode.Hybrid => buf != null
                ? dxOut * (1.0 - vp.SampleMix) + smpOut * vp.SampleMix
                : dxOut,
            _ => dxOut
        };

        if (vp.Drive > 0.001)
        {
            double gain = 1.0 + vp.Drive * 6.0;
            combined = Math.Tanh(combined * gain) / Math.Tanh(gain * 0.85 + 0.15);
        }

        return combined * vp.Level;
    }

    private double RenderDx7Sample(DrumVoiceParams vp)
    {
        var patch = vp.Dx7;
        var algo = Dx7Algorithms.Get(patch.Algorithm);

        // LFO step (0..99 -> ~0.1 Hz to 45 Hz)
        double lfoFreq = 0.1 + Math.Pow(patch.LfoSpeed / 99.0, 2.2) * 42.0;
        _lfoPhase += lfoFreq / SampleRate;
        if (_lfoPhase >= 1.0) _lfoPhase -= 1.0;

        double lfoVal = patch.LfoWave switch
        {
            0 => 1.0 - 4.0 * Math.Abs(_lfoPhase - 0.5), // Triangle
            1 => 1.0 - 2.0 * _lfoPhase,                 // Saw Down
            2 => 2.0 * _lfoPhase - 1.0,                 // Saw Up
            3 => _lfoPhase < 0.5 ? 1.0 : -1.0,          // Square
            _ => Math.Sin(_lfoPhase * TwoPi)            // Sine / default
        };

        double pitchEgSemi = _pitchEnv.NextSemitones();
        double lfoPitchSemi = lfoVal * (patch.LfoPitchModDepth / 99.0) * (patch.PitchModSensitivity / 7.0) * 2.5;
        double effectiveNote = _midiNote + (patch.Transpose - 24) + vp.PitchShiftSemitones + pitchEgSemi + lfoPitchSemi;
        double baseFreq = 440.0 * Math.Pow(2.0, (effectiveNote - 69.0) / 12.0);

        // Authentic DX7 feedback gain (0..7)
        double fbGain = patch.Feedback > 0
            ? Math.Pow(2.0, patch.Feedback - 7) * Math.PI * 1.15
            : 0.0;

        double modScale = Math.Clamp(vp.ModDepthScale, 0.1, 2.5);
        double carrierSum = 0.0;
        int carrierCount = 0;
        bool anyCarrierActive = false;

        // Evaluate OP6 (index 0) -> OP1 (index 5) so modulators always precede carriers
        for (int i = 0; i < 6; i++)
        {
            var op = patch.Operators[i];
            double envGain = _envs[i].NextGain();
            if (algo.IsCarrier[i] && _envs[i].IsActive)
            {
                anyCarrierActive = true;
            }

            if (!op.Enabled || op.OutputLevel <= 0 || envGain <= 0.00001)
            {
                _opOut[i] = 0.0;
                if (algo.IsCarrier[i]) carrierCount++;
                continue;
            }

            double freq = ComputeOperatorFrequency(op, baseFreq);
            _phases[i] += TwoPi * freq / SampleRate;
            if (_phases[i] >= TwoPi) _phases[i] -= TwoPi;

            // Gather phase modulation from upstream modulators
            double phaseMod = 0.0;
            var sources = algo.ModulatorsOf[i];
            for (int m = 0; m < sources.Length; m++)
            {
                phaseMod += _opOut[sources[m]] * MaxModIndexRad * modScale;
            }

            // Apply DX7 2-sample averaged feedback loop
            if (i == algo.FeedbackDestOp && fbGain > 0.0)
            {
                phaseMod += (_fb1 + _fb2) * 0.5 * fbGain;
            }

            // Velocity sensitivity (0..7)
            double velSens = op.KeyVelocitySensitivity / 7.0;
            double velFactor = (1.0 - velSens) + velSens * _velocity;

            // LFO Amp Modulation
            double amFactor = 1.0;
            if (op.AmpModSensitivity > 0 && patch.LfoAmpModDepth > 0)
            {
                double amDepth = (patch.LfoAmpModDepth / 99.0) * (op.AmpModSensitivity / 3.0) * 0.5;
                amFactor = 1.0 - amDepth * (lfoVal * 0.5 + 0.5);
            }

            double opLevelGain = Dx7Envelope.Dx7LevelToGain(op.OutputLevel);
            double sample = Math.Sin(_phases[i] + phaseMod) * envGain * opLevelGain * velFactor * amFactor;
            _opOut[i] = sample;

            if (i == algo.FeedbackSourceOp)
            {
                _fb2 = _fb1;
                _fb1 = sample;
            }

            if (algo.IsCarrier[i])
            {
                carrierSum += sample;
                carrierCount++;
            }
        }

        if (!anyCarrierActive)
        {
            _isActive = false;
        }

        double norm = carrierCount > 0 ? 1.0 / Math.Sqrt(carrierCount) : 1.0;
        return carrierSum * norm;
    }

    public static double ComputeOperatorFrequency(Dx7OperatorParams op, double baseNoteFreqHz)
    {
        double freq;
        if (op.OscMode == 1)
        {
            // Authentic DX7 Fixed Frequency Mode: 10^(Coarse % 4 + Fine / 100) Hz (1 Hz .. 9772 Hz)
            double exponent = (op.FreqCoarse & 0x03) + (op.FreqFine / 100.0);
            freq = Math.Pow(10.0, exponent);
        }
        else
        {
            // Authentic DX7 Ratio Mode: Coarse 0 = 0.5, 1..31 = 1..31, scaled by (1 + Fine/100)
            double coarse = op.FreqCoarse == 0 ? 0.5 : op.FreqCoarse;
            double ratio = coarse * (1.0 + op.FreqFine / 100.0);
            freq = baseNoteFreqHz * ratio;
        }

        // Subtle DX7 detune (-7..+7)
        double detuneOffset = (op.Detune - 7) * 0.08 * (1.0 + freq * 0.0005);
        return Math.Clamp(freq + detuneOffset, 1.0, 18500.0);
    }

    private double RenderSampleBuffer(SampleBuffer buf, DrumVoiceParams vp)
    {
        if (_sampleChoking)
        {
            _sampleChokeGain *= Math.Exp(-1000.0 / (SampleRate * 2.0));
            if (_sampleChokeGain < 0.001)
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
        double rate = Math.Pow(2.0, vp.PitchShiftSemitones / 12.0);
        _samplePos += Math.Clamp(rate, 0.25, 4.0);

        return s * _velocity * (_sampleChoking ? _sampleChokeGain : 1.0);
    }

    public static float[] RenderPreviewWaveform(DrumVoiceParams vp, SampleBuffer? sample, int lengthSamples = 8820)
    {
        var voice = new Dx7Voice();
        voice.SetSample(sample);
        voice.Trigger(0.95, vp);

        var output = new float[lengthSamples];
        for (int i = 0; i < lengthSamples; i++)
        {
            output[i] = (float)Math.Clamp(voice.NextSample(vp), -1.0, 1.0);
        }
        return output;
    }
}
