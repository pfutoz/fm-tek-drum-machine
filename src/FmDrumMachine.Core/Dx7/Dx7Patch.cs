namespace FmDrumMachine.Core.Dx7;

/// <summary>
/// Parameters for a single Yamaha DX7 FM operator (OP6..OP1).
/// Values match the official 155-byte VCED specification.
/// </summary>
public sealed class Dx7OperatorParams
{
    public int EgRate1 { get; set; } = 99;
    public int EgRate2 { get; set; } = 99;
    public int EgRate3 { get; set; } = 99;
    public int EgRate4 { get; set; } = 99;

    public int EgLevel1 { get; set; } = 99;
    public int EgLevel2 { get; set; } = 99;
    public int EgLevel3 { get; set; } = 99;
    public int EgLevel4 { get; set; } = 0;

    public int KbdLevSclBrkPt { get; set; } = 39;     // 0..99 (39 = C3)
    public int KbdLevSclLftDepth { get; set; } = 0;   // 0..99
    public int KbdLevSclRhtDepth { get; set; } = 0;   // 0..99
    public int KbdLevSclLftCurve { get; set; } = 0;   // 0..3 (-LIN, -EXP, +EXP, +LIN)
    public int KbdLevSclRhtCurve { get; set; } = 0;   // 0..3
    public int KbdRateScaling { get; set; } = 0;      // 0..7

    public int AmpModSensitivity { get; set; } = 0;   // 0..3
    public int KeyVelocitySensitivity { get; set; } = 2; // 0..7
    public int OutputLevel { get; set; } = 0;         // 0..99

    /// <summary>0 = Ratio, 1 = Fixed Hz</summary>
    public int OscMode { get; set; } = 0;
    public int FreqCoarse { get; set; } = 1;          // 0..31
    public int FreqFine { get; set; } = 0;            // 0..99
    public int Detune { get; set; } = 7;              // 0..14 (7 = center / 0)

    /// <summary>UI helper toggle (not part of raw SysEx, defaults to true).</summary>
    public bool Enabled { get; set; } = true;

    public Dx7OperatorParams Clone() => new()
    {
        EgRate1 = EgRate1,
        EgRate2 = EgRate2,
        EgRate3 = EgRate3,
        EgRate4 = EgRate4,
        EgLevel1 = EgLevel1,
        EgLevel2 = EgLevel2,
        EgLevel3 = EgLevel3,
        EgLevel4 = EgLevel4,
        KbdLevSclBrkPt = KbdLevSclBrkPt,
        KbdLevSclLftDepth = KbdLevSclLftDepth,
        KbdLevSclRhtDepth = KbdLevSclRhtDepth,
        KbdLevSclLftCurve = KbdLevSclLftCurve,
        KbdLevSclRhtCurve = KbdLevSclRhtCurve,
        KbdRateScaling = KbdRateScaling,
        AmpModSensitivity = AmpModSensitivity,
        KeyVelocitySensitivity = KeyVelocitySensitivity,
        OutputLevel = OutputLevel,
        OscMode = OscMode,
        FreqCoarse = FreqCoarse,
        FreqFine = FreqFine,
        Detune = Detune,
        Enabled = Enabled
    };
}

/// <summary>
/// Full Yamaha DX7 single voice patch (155 parameters).
/// Operators array order matches DX7 SysEx order: [0]=OP6, [1]=OP5, [2]=OP4, [3]=OP3, [4]=OP2, [5]=OP1.
/// </summary>
public sealed class Dx7Patch
{
    public string Name { get; set; } = "INIT VOICE";

    /// <summary>Index 0 = OP6 ... Index 5 = OP1 (matching DX7 SysEx order).</summary>
    public Dx7OperatorParams[] Operators { get; set; } = CreateDefaultOperators();

    public int PitchEgRate1 { get; set; } = 99;
    public int PitchEgRate2 { get; set; } = 99;
    public int PitchEgRate3 { get; set; } = 99;
    public int PitchEgRate4 { get; set; } = 99;
    public int PitchEgLevel1 { get; set; } = 50;
    public int PitchEgLevel2 { get; set; } = 50;
    public int PitchEgLevel3 { get; set; } = 50;
    public int PitchEgLevel4 { get; set; } = 50;

    /// <summary>0..31 (displayed as Algorithm 1..32)</summary>
    public int Algorithm { get; set; } = 0;

    /// <summary>0..7</summary>
    public int Feedback { get; set; } = 0;

    /// <summary>0 = Off, 1 = On</summary>
    public int OscKeySync { get; set; } = 1;

    public int LfoSpeed { get; set; } = 35;
    public int LfoDelay { get; set; } = 0;
    public int LfoPitchModDepth { get; set; } = 0;
    public int LfoAmpModDepth { get; set; } = 0;
    public int LfoSync { get; set; } = 1;
    public int LfoWave { get; set; } = 0;             // 0=Tri, 1=SawDown, 2=SawUp, 3=Square, 4=Sine, 5=S&H
    public int PitchModSensitivity { get; set; } = 3; // 0..7

    /// <summary>0..48 (24 = C3 / 0 semitones)</summary>
    public int Transpose { get; set; } = 24;

    public static Dx7OperatorParams[] CreateDefaultOperators()
    {
        var ops = new Dx7OperatorParams[6];
        for (int i = 0; i < 6; i++)
        {
            ops[i] = new Dx7OperatorParams { OutputLevel = i == 5 ? 99 : 0 };
        }
        return ops;
    }

    /// <summary>Convenience accessor by DX7 operator number (1..6).</summary>
    public Dx7OperatorParams GetOp(int opNumber1To6) => Operators[6 - opNumber1To6];

    public Dx7Patch Clone()
    {
        var copy = new Dx7Patch
        {
            Name = Name,
            Operators = new Dx7OperatorParams[6],
            PitchEgRate1 = PitchEgRate1,
            PitchEgRate2 = PitchEgRate2,
            PitchEgRate3 = PitchEgRate3,
            PitchEgRate4 = PitchEgRate4,
            PitchEgLevel1 = PitchEgLevel1,
            PitchEgLevel2 = PitchEgLevel2,
            PitchEgLevel3 = PitchEgLevel3,
            PitchEgLevel4 = PitchEgLevel4,
            Algorithm = Algorithm,
            Feedback = Feedback,
            OscKeySync = OscKeySync,
            LfoSpeed = LfoSpeed,
            LfoDelay = LfoDelay,
            LfoPitchModDepth = LfoPitchModDepth,
            LfoAmpModDepth = LfoAmpModDepth,
            LfoSync = LfoSync,
            LfoWave = LfoWave,
            PitchModSensitivity = PitchModSensitivity,
            Transpose = Transpose
        };
        for (int i = 0; i < 6; i++)
        {
            copy.Operators[i] = Operators[i].Clone();
        }
        return copy;
    }
}

public sealed class Dx7Cartridge
{
    public string Name { get; set; } = "Built-in Cartridge";
    public string? FilePath { get; set; }
    public List<Dx7Patch> Patches { get; set; } = new(32);
}
