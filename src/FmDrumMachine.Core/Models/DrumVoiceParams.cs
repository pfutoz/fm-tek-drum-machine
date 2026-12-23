using FmDrumMachine.Core.Dx7;

namespace FmDrumMachine.Core.Models;

public sealed class DrumVoiceParams
{
    public DrumTrackType TrackType { get; set; }
    public VoiceSourceMode SourceMode { get; set; } = VoiceSourceMode.FmSynth; // FmSynth = DX7 6-Op

    /// <summary>Full 155-parameter Yamaha DX7 patch assigned to this drum track.</summary>
    public Dx7Patch Dx7 { get; set; } = new();

    /// <summary>MIDI note used when the sequencer triggers this DX7 voice (e.g. 36=C2, 60=C4).</summary>
    public int TriggerMidiNote { get; set; } = 60;

    /// <summary>Gate length in ms before automatic NoteOff triggers DX7 EG Stage 4 release.</summary>
    public double GateMs { get; set; } = 160.0;

    // Live Non-Destructive Macro Controls (applied on top of any loaded .syx patch)
    /// <summary>Modulator output multiplier (0.25..2.0, 1.0 = authentic .syx level).</summary>
    public double ModDepthScale { get; set; } = 1.0;

    /// <summary>EG speed multiplier (0.3..3.0, >1.0 = tighter/faster percussive decay).</summary>
    public double EgSpeedScale { get; set; } = 1.0;

    /// <summary>Fine/coarse pitch transpose offset in semitones (-24..+24).</summary>
    public double PitchShiftSemitones { get; set; } = 0.0;

    /// <summary>Post-DX7 saturation / punch (0..1).</summary>
    public double Drive { get; set; } = 0.18;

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
        Dx7 = Dx7.Clone(),
        TriggerMidiNote = TriggerMidiNote,
        GateMs = GateMs,
        ModDepthScale = ModDepthScale,
        EgSpeedScale = EgSpeedScale,
        PitchShiftSemitones = PitchShiftSemitones,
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
