namespace FmDrumMachine.Core.Models;

public sealed class DrumVoiceParams
{
    public DrumTrackType TrackType { get; set; }
    public VoiceSourceMode SourceMode { get; set; } = VoiceSourceMode.FmSynth;

    // Core FM Synthesis Parameters
    public double PitchHz { get; set; } = 120.0;
    public double DecayMs { get; set; } = 220.0;
    public double PitchEnvAmount { get; set; } = 24.0;   // Semitones
    public double PitchEnvDecayMs { get; set; } = 35.0;  // Milliseconds
    public double FmRatio { get; set; } = 1.5;           // Modulator / Carrier ratio
    public double FmDepth { get; set; } = 3.0;           // Modulation index
    public double FmDecayMs { get; set; } = 90.0;        // Modulator envelope decay
    public double NoiseMix { get; set; } = 0.0;          // 0..1
    public double FilterCutoff { get; set; } = 0.75;     // 0..1 normalized tone
    public double Drive { get; set; } = 0.2;             // 0..1 saturation

    // Mixer & Groove Parameters
    public double Level { get; set; } = 0.85;            // 0..1
    public double Pan { get; set; } = 0.0;               // -1..+1
    public double DuckAmount { get; set; } = 0.0;        // 0..1 sidechain from Kick
    public bool IsMuted { get; set; }
    public bool IsSolo { get; set; }

    // Optional User WAV Sample
    public string? SamplePath { get; set; }
    public double SampleMix { get; set; } = 0.5;         // Used in Hybrid mode

    public DrumVoiceParams Clone() => new()
    {
        TrackType = TrackType,
        SourceMode = SourceMode,
        PitchHz = PitchHz,
        DecayMs = DecayMs,
        PitchEnvAmount = PitchEnvAmount,
        PitchEnvDecayMs = PitchEnvDecayMs,
        FmRatio = FmRatio,
        FmDepth = FmDepth,
        FmDecayMs = FmDecayMs,
        NoiseMix = NoiseMix,
        FilterCutoff = FilterCutoff,
        Drive = Drive,
        Level = Level,
        Pan = Pan,
        DuckAmount = DuckAmount,
        IsMuted = IsMuted,
        IsSolo = IsSolo,
        SamplePath = SamplePath,
        SampleMix = SampleMix
    };
}
