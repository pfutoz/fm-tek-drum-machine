using FmDrumMachine.Core.Dx7;

namespace FmDrumMachine.Audio.Dx7;

/// <summary>
/// Authentic 4-stage Yamaha DX7 Rate/Level Envelope Generator (R1/L1 -> R2/L2 -> R3/L3 [sustain] -> R4/L4).
/// Operates in DX7's internal 0..99 logarithmic level domain and converts to linear amplitude.
/// </summary>
public struct Dx7Envelope
{
    private int _stage;          // 0..3 active, 4 = finished
    private double _level;       // 0..99 internal DX7 level
    private double _target;
    private double _stepPerSample;

    private int _r1, _r2, _r3, _r4;
    private int _l1, _l2, _l3, _l4;
    private double _speedScale;

    public bool IsActive => _stage < 4;

    public void Trigger(Dx7OperatorParams op, double speedScale = 1.0)
    {
        _r1 = Math.Clamp(op.EgRate1, 0, 99);
        _r2 = Math.Clamp(op.EgRate2, 0, 99);
        _r3 = Math.Clamp(op.EgRate3, 0, 99);
        _r4 = Math.Clamp(op.EgRate4, 0, 99);
        _l1 = Math.Clamp(op.EgLevel1, 0, 99);
        _l2 = Math.Clamp(op.EgLevel2, 0, 99);
        _l3 = Math.Clamp(op.EgLevel3, 0, 99);
        _l4 = Math.Clamp(op.EgLevel4, 0, 99);
        _speedScale = Math.Clamp(speedScale, 0.25, 4.0);

        _level = _l4;
        EnterStage(0);
    }

    public void NoteOff()
    {
        if (_stage < 3)
        {
            EnterStage(3);
        }
    }

    public void ForceChoke()
    {
        _stage = 3;
        _target = 0.0;
        _stepPerSample = -99.0 / (44100.0 * 0.006); // 6ms fast choke
    }

    public double NextGain()
    {
        if (_stage >= 4) return 0.0;

        if (_stage != 2 || Math.Abs(_level - _target) > 0.01)
        {
            _level += _stepPerSample;
            bool reached = (_stepPerSample >= 0.0 && _level >= _target) ||
                           (_stepPerSample <= 0.0 && _level <= _target);
            if (reached)
            {
                _level = _target;
                if (_stage == 0) EnterStage(1);
                else if (_stage == 1) EnterStage(2);
                else if (_stage == 3)
                {
                    _stage = 4;
                    if (_l4 == 0) return 0.0;
                }
            }
        }

        return Dx7LevelToGain(_level);
    }

    private void EnterStage(int stage)
    {
        _stage = stage;
        int rate = stage switch { 0 => _r1, 1 => _r2, 2 => _r3, _ => _r4 };
        _target = stage switch { 0 => _l1, 1 => _l2, 2 => _l3, _ => _l4 };

        double delta = _target - _level;
        if (Math.Abs(delta) < 0.001)
        {
            _stepPerSample = 0.0;
            if (stage == 0) { EnterStage(1); return; }
            if (stage == 1) { EnterStage(2); return; }
            if (stage == 3) { _stage = 4; return; }
            return;
        }

        // DX7 rate curve: 99 -> ~0.5ms, 75 -> ~45ms, 50 -> ~400ms, 25 -> ~3.5s, 0 -> ~28s
        bool isAttack = delta > 0.0;
        double fullSpanSeconds = Math.Pow(2.0, (99.0 - rate) / 6.3) * (isAttack ? 0.0005 : 0.0012);
        fullSpanSeconds /= _speedScale;
        double durationSeconds = Math.Max(0.0003, fullSpanSeconds * (Math.Abs(delta) / 99.0));
        _stepPerSample = delta / (durationSeconds * 44100.0);
    }

    /// <summary>Converts DX7 0..99 log level to 0..1 linear gain (~0.75 dB/step).</summary>
    public static double Dx7LevelToGain(double level0To99)
    {
        if (level0To99 <= 0.5) return 0.0;
        double db = (level0To99 - 99.0) * 0.75; // 99 -> 0 dB, 0 -> -74.25 dB
        return Math.Pow(10.0, db / 20.0);
    }
}

/// <summary>
/// 4-stage Yamaha DX7 Pitch Envelope Generator (centered at level 50 = 0 semitones).
/// </summary>
public struct Dx7PitchEnvelope
{
    private int _stage;
    private double _level;
    private double _target;
    private double _stepPerSample;

    private int _r1, _r2, _r3, _r4;
    private int _l1, _l2, _l3, _l4;
    private double _speedScale;

    public void Trigger(Dx7Patch patch, double speedScale = 1.0)
    {
        _r1 = Math.Clamp(patch.PitchEgRate1, 0, 99);
        _r2 = Math.Clamp(patch.PitchEgRate2, 0, 99);
        _r3 = Math.Clamp(patch.PitchEgRate3, 0, 99);
        _r4 = Math.Clamp(patch.PitchEgRate4, 0, 99);
        _l1 = Math.Clamp(patch.PitchEgLevel1, 0, 99);
        _l2 = Math.Clamp(patch.PitchEgLevel2, 0, 99);
        _l3 = Math.Clamp(patch.PitchEgLevel3, 0, 99);
        _l4 = Math.Clamp(patch.PitchEgLevel4, 0, 99);
        _speedScale = Math.Clamp(speedScale, 0.25, 4.0);

        _level = _l4;
        EnterStage(0);
    }

    public void NoteOff()
    {
        if (_stage < 3) EnterStage(3);
    }

    public double NextSemitones()
    {
        if (_stage < 4 && (_stage != 2 || Math.Abs(_level - _target) > 0.01))
        {
            _level += _stepPerSample;
            bool reached = (_stepPerSample >= 0.0 && _level >= _target) ||
                           (_stepPerSample <= 0.0 && _level <= _target);
            if (reached)
            {
                _level = _target;
                if (_stage == 0) EnterStage(1);
                else if (_stage == 1) EnterStage(2);
                else if (_stage == 3) _stage = 4;
            }
        }

        // Authentic DX7 Pitch EG range: +/- 4 octaves (+/- 48 semitones) across 0..99 centered at 50
        return (_level - 50.0) * (48.0 / 50.0);
    }

    private void EnterStage(int stage)
    {
        _stage = stage;
        int rate = stage switch { 0 => _r1, 1 => _r2, 2 => _r3, _ => _r4 };
        _target = stage switch { 0 => _l1, 1 => _l2, 2 => _l3, _ => _l4 };

        double delta = _target - _level;
        if (Math.Abs(delta) < 0.001)
        {
            _stepPerSample = 0.0;
            if (stage == 0) { EnterStage(1); return; }
            if (stage == 1) { EnterStage(2); return; }
            if (stage == 3) { _stage = 4; return; }
            return;
        }

        double fullSpanSeconds = Math.Pow(2.0, (99.0 - rate) / 6.5) * 0.0012 / _speedScale;
        double durationSeconds = Math.Max(0.0004, fullSpanSeconds * (Math.Abs(delta) / 50.0));
        _stepPerSample = delta / (durationSeconds * 44100.0);
    }
}
