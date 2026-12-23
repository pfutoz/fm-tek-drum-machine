using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Core.Presets;

public static class BuiltInKits
{
    public static IReadOnlyList<DrumKit> All { get; } =
    [
        CreateCyberTechno(),
        CreateFmTechno(),
        CreateDxElectro(),
        CreateMegaDriveFm(),
        CreateIndustrialMetal(),
        CreateMinimalDeep()
    ];

    public static DrumKit CreateCyberTechno() => new()
    {
        Name = "Cyber Techno (Default)",
        Description = "Futuristic Berlin/Detroit FM techno kit with deep sub punch, resonant metallic hats, and sci-fi percs.",
        Voices =
        [
            BuiltInVoicePresets.GetForTrack(DrumTrackType.Kick)[0].Params.Clone(),      // Cyber Punch
            BuiltInVoicePresets.GetForTrack(DrumTrackType.Snare)[0].Params.Clone(),     // Plasma Snare
            BuiltInVoicePresets.GetForTrack(DrumTrackType.Clap)[0].Params.Clone(),      // Cyber Clap
            BuiltInVoicePresets.GetForTrack(DrumTrackType.ClosedHat)[0].Params.Clone(), // Titanium Tick
            BuiltInVoicePresets.GetForTrack(DrumTrackType.OpenHat)[0].Params.Clone(),   // Cyber Shimmer
            BuiltInVoicePresets.GetForTrack(DrumTrackType.LowTom)[0].Params.Clone(),    // Techno Rumble Sub
            BuiltInVoicePresets.GetForTrack(DrumTrackType.HighTom)[0].Params.Clone(),   // Sci-Fi Blip Tom
            BuiltInVoicePresets.GetForTrack(DrumTrackType.Rim)[0].Params.Clone(),       // Quantum Click
            BuiltInVoicePresets.GetForTrack(DrumTrackType.Cowbell)[0].Params.Clone(),   // Cyber Bell
            BuiltInVoicePresets.GetForTrack(DrumTrackType.FmPerc)[0].Params.Clone()     // Hyper Zap
        ]
    };

    public static DrumKit CreateFmTechno() => new()
    {
        Name = "FM Techno Classic",
        Description = "Punchy FM kick, crisp metallic hats, and sharp techno percussion.",
        Voices =
        [
            new() { TrackType = DrumTrackType.Kick, PitchHz = 50, DecayMs = 340, PitchEnvAmount = 34, PitchEnvDecayMs = 42, FmRatio = 1.5, FmDepth = 2.4, FmDecayMs = 28, NoiseMix = 0.03, FilterCutoff = 0.72, Drive = 0.42, Level = 0.95 },
            new() { TrackType = DrumTrackType.Snare, PitchHz = 185, DecayMs = 190, PitchEnvAmount = 14, PitchEnvDecayMs = 24, FmRatio = 2.71, FmDepth = 3.8, FmDecayMs = 65, NoiseMix = 0.58, FilterCutoff = 0.68, Drive = 0.30, Level = 0.82 },
            new() { TrackType = DrumTrackType.Clap, PitchHz = 420, DecayMs = 210, PitchEnvAmount = 6, PitchEnvDecayMs = 18, FmRatio = 3.41, FmDepth = 4.2, FmDecayMs = 55, NoiseMix = 0.78, FilterCutoff = 0.62, Drive = 0.28, Level = 0.78, DuckAmount = 0.15 },
            new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 520, DecayMs = 55, PitchEnvAmount = 2, PitchEnvDecayMs = 10, FmRatio = 2.73, FmDepth = 7.5, FmDecayMs = 45, NoiseMix = 0.35, FilterCutoff = 0.82, Drive = 0.18, Level = 0.72, Pan = -0.15, DuckAmount = 0.20 },
            new() { TrackType = DrumTrackType.OpenHat, PitchHz = 540, DecayMs = 310, PitchEnvAmount = 2, PitchEnvDecayMs = 12, FmRatio = 2.73, FmDepth = 8.0, FmDecayMs = 220, NoiseMix = 0.40, FilterCutoff = 0.80, Drive = 0.18, Level = 0.68, Pan = 0.18, DuckAmount = 0.35 },
            new() { TrackType = DrumTrackType.LowTom, PitchHz = 88, DecayMs = 260, PitchEnvAmount = 18, PitchEnvDecayMs = 55, FmRatio = 1.41, FmDepth = 2.8, FmDecayMs = 95, NoiseMix = 0.04, FilterCutoff = 0.75, Drive = 0.25, Level = 0.80, Pan = -0.25 },
            new() { TrackType = DrumTrackType.HighTom, PitchHz = 165, DecayMs = 210, PitchEnvAmount = 16, PitchEnvDecayMs = 45, FmRatio = 1.41, FmDepth = 3.2, FmDecayMs = 80, NoiseMix = 0.04, FilterCutoff = 0.78, Drive = 0.25, Level = 0.78, Pan = 0.25 },
            new() { TrackType = DrumTrackType.Rim, PitchHz = 480, DecayMs = 48, PitchEnvAmount = 12, PitchEnvDecayMs = 10, FmRatio = 2.41, FmDepth = 5.5, FmDecayMs = 22, NoiseMix = 0.15, FilterCutoff = 0.74, Drive = 0.35, Level = 0.76, Pan = -0.10 },
            new() { TrackType = DrumTrackType.Cowbell, PitchHz = 560, DecayMs = 240, PitchEnvAmount = 1, PitchEnvDecayMs = 12, FmRatio = 1.498, FmDepth = 4.8, FmDecayMs = 170, NoiseMix = 0.02, FilterCutoff = 0.72, Drive = 0.25, Level = 0.66, Pan = 0.22 },
            new() { TrackType = DrumTrackType.FmPerc, PitchHz = 320, DecayMs = 160, PitchEnvAmount = 28, PitchEnvDecayMs = 60, FmRatio = 3.14, FmDepth = 6.2, FmDecayMs = 110, NoiseMix = 0.05, FilterCutoff = 0.82, Drive = 0.30, Level = 0.72, Pan = -0.20, DuckAmount = 0.20 }
        ]
    };

    public static DrumKit CreateDxElectro() => new()
    {
        Name = "DX Electro",
        Description = "Crisp 80s/90s Yamaha DX-inspired electro funk FM drum kit.",
        Voices =
        [
            new() { TrackType = DrumTrackType.Kick, PitchHz = 56, DecayMs = 280, PitchEnvAmount = 28, PitchEnvDecayMs = 34, FmRatio = 2.0, FmDepth = 1.8, FmDecayMs = 22, NoiseMix = 0.02, FilterCutoff = 0.80, Drive = 0.22, Level = 0.92 },
            new() { TrackType = DrumTrackType.Snare, PitchHz = 220, DecayMs = 160, PitchEnvAmount = 18, PitchEnvDecayMs = 20, FmRatio = 3.5, FmDepth = 4.6, FmDecayMs = 55, NoiseMix = 0.50, FilterCutoff = 0.76, Drive = 0.20, Level = 0.84 },
            new() { TrackType = DrumTrackType.Clap, PitchHz = 490, DecayMs = 190, PitchEnvAmount = 4, PitchEnvDecayMs = 15, FmRatio = 2.91, FmDepth = 3.8, FmDecayMs = 50, NoiseMix = 0.72, FilterCutoff = 0.70, Drive = 0.18, Level = 0.76 },
            new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 680, DecayMs = 45, PitchEnvAmount = 0, PitchEnvDecayMs = 8, FmRatio = 3.17, FmDepth = 8.5, FmDecayMs = 38, NoiseMix = 0.28, FilterCutoff = 0.88, Drive = 0.10, Level = 0.70, Pan = -0.18 },
            new() { TrackType = DrumTrackType.OpenHat, PitchHz = 680, DecayMs = 280, PitchEnvAmount = 0, PitchEnvDecayMs = 10, FmRatio = 3.17, FmDepth = 8.8, FmDecayMs = 240, NoiseMix = 0.30, FilterCutoff = 0.86, Drive = 0.10, Level = 0.66, Pan = 0.18 },
            new() { TrackType = DrumTrackType.LowTom, PitchHz = 110, DecayMs = 240, PitchEnvAmount = 24, PitchEnvDecayMs = 68, FmRatio = 1.0, FmDepth = 2.2, FmDecayMs = 85, NoiseMix = 0.0, FilterCutoff = 0.85, Drive = 0.15, Level = 0.78, Pan = -0.30 },
            new() { TrackType = DrumTrackType.HighTom, PitchHz = 210, DecayMs = 185, PitchEnvAmount = 22, PitchEnvDecayMs = 55, FmRatio = 1.0, FmDepth = 2.5, FmDecayMs = 70, NoiseMix = 0.0, FilterCutoff = 0.85, Drive = 0.15, Level = 0.76, Pan = 0.30 },
            new() { TrackType = DrumTrackType.Rim, PitchHz = 620, DecayMs = 40, PitchEnvAmount = 8, PitchEnvDecayMs = 8, FmRatio = 2.0, FmDepth = 4.2, FmDecayMs = 18, NoiseMix = 0.10, FilterCutoff = 0.82, Drive = 0.20, Level = 0.74 },
            new() { TrackType = DrumTrackType.Cowbell, PitchHz = 540, DecayMs = 290, PitchEnvAmount = 0, PitchEnvDecayMs = 10, FmRatio = 1.495, FmDepth = 5.4, FmDecayMs = 220, NoiseMix = 0.0, FilterCutoff = 0.78, Drive = 0.15, Level = 0.72, Pan = 0.20 },
            new() { TrackType = DrumTrackType.FmPerc, PitchHz = 440, DecayMs = 190, PitchEnvAmount = 36, PitchEnvDecayMs = 75, FmRatio = 2.0, FmDepth = 5.0, FmDecayMs = 120, NoiseMix = 0.0, FilterCutoff = 0.88, Drive = 0.18, Level = 0.74, Pan = -0.25 }
        ]
    };

    public static DrumKit CreateMegaDriveFm() => new()
    {
        Name = "MD / Chiptune FM",
        Description = "Gritty YM2612 / 16-bit console style crunchy FM percussion.",
        Voices =
        [
            new() { TrackType = DrumTrackType.Kick, PitchHz = 62, DecayMs = 210, PitchEnvAmount = 38, PitchEnvDecayMs = 30, FmRatio = 1.0, FmDepth = 4.5, FmDecayMs = 26, NoiseMix = 0.06, FilterCutoff = 0.70, Drive = 0.55, Level = 0.92 },
            new() { TrackType = DrumTrackType.Snare, PitchHz = 210, DecayMs = 145, PitchEnvAmount = 20, PitchEnvDecayMs = 18, FmRatio = 4.13, FmDepth = 7.2, FmDecayMs = 60, NoiseMix = 0.65, FilterCutoff = 0.74, Drive = 0.48, Level = 0.84 },
            new() { TrackType = DrumTrackType.Clap, PitchHz = 390, DecayMs = 165, PitchEnvAmount = 10, PitchEnvDecayMs = 14, FmRatio = 5.21, FmDepth = 6.5, FmDecayMs = 45, NoiseMix = 0.80, FilterCutoff = 0.68, Drive = 0.42, Level = 0.76 },
            new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 760, DecayMs = 42, PitchEnvAmount = 4, PitchEnvDecayMs = 8, FmRatio = 4.71, FmDepth = 10.5, FmDecayMs = 35, NoiseMix = 0.45, FilterCutoff = 0.86, Drive = 0.35, Level = 0.70 },
            new() { TrackType = DrumTrackType.OpenHat, PitchHz = 760, DecayMs = 230, PitchEnvAmount = 4, PitchEnvDecayMs = 10, FmRatio = 4.71, FmDepth = 11.0, FmDecayMs = 190, NoiseMix = 0.48, FilterCutoff = 0.84, Drive = 0.35, Level = 0.66 },
            new() { TrackType = DrumTrackType.LowTom, PitchHz = 95, DecayMs = 190, PitchEnvAmount = 28, PitchEnvDecayMs = 52, FmRatio = 2.0, FmDepth = 4.8, FmDecayMs = 70, NoiseMix = 0.05, FilterCutoff = 0.76, Drive = 0.40, Level = 0.80, Pan = -0.20 },
            new() { TrackType = DrumTrackType.HighTom, PitchHz = 185, DecayMs = 155, PitchEnvAmount = 26, PitchEnvDecayMs = 42, FmRatio = 2.0, FmDepth = 5.2, FmDecayMs = 60, NoiseMix = 0.05, FilterCutoff = 0.78, Drive = 0.40, Level = 0.78, Pan = 0.20 },
            new() { TrackType = DrumTrackType.Rim, PitchHz = 560, DecayMs = 36, PitchEnvAmount = 16, PitchEnvDecayMs = 9, FmRatio = 3.0, FmDepth = 6.8, FmDecayMs = 16, NoiseMix = 0.12, FilterCutoff = 0.80, Drive = 0.45, Level = 0.75 },
            new() { TrackType = DrumTrackType.Cowbell, PitchHz = 640, DecayMs = 210, PitchEnvAmount = 2, PitchEnvDecayMs = 10, FmRatio = 1.618, FmDepth = 7.4, FmDecayMs = 150, NoiseMix = 0.04, FilterCutoff = 0.80, Drive = 0.42, Level = 0.70 },
            new() { TrackType = DrumTrackType.FmPerc, PitchHz = 520, DecayMs = 140, PitchEnvAmount = 42, PitchEnvDecayMs = 45, FmRatio = 2.5, FmDepth = 8.5, FmDecayMs = 95, NoiseMix = 0.06, FilterCutoff = 0.86, Drive = 0.48, Level = 0.74 }
        ]
    };

    public static DrumKit CreateIndustrialMetal() => new()
    {
        Name = "Industrial Metal",
        Description = "Aggressive distorted kicks and harsh inharmonic metallic FM clangs.",
        Voices =
        [
            new() { TrackType = DrumTrackType.Kick, PitchHz = 46, DecayMs = 420, PitchEnvAmount = 38, PitchEnvDecayMs = 52, FmRatio = 1.27, FmDepth = 4.2, FmDecayMs = 48, NoiseMix = 0.08, FilterCutoff = 0.66, Drive = 0.82, Level = 0.96 },
            new() { TrackType = DrumTrackType.Snare, PitchHz = 165, DecayMs = 240, PitchEnvAmount = 16, PitchEnvDecayMs = 28, FmRatio = 2.37, FmDepth = 7.8, FmDecayMs = 110, NoiseMix = 0.62, FilterCutoff = 0.65, Drive = 0.68, Level = 0.84 },
            new() { TrackType = DrumTrackType.Clap, PitchHz = 340, DecayMs = 260, PitchEnvAmount = 8, PitchEnvDecayMs = 22, FmRatio = 3.73, FmDepth = 8.2, FmDecayMs = 95, NoiseMix = 0.75, FilterCutoff = 0.60, Drive = 0.60, Level = 0.80, DuckAmount = 0.25 },
            new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 440, DecayMs = 68, PitchEnvAmount = 3, PitchEnvDecayMs = 12, FmRatio = 3.47, FmDepth = 10.8, FmDecayMs = 58, NoiseMix = 0.42, FilterCutoff = 0.78, Drive = 0.50, Level = 0.72, DuckAmount = 0.30 },
            new() { TrackType = DrumTrackType.OpenHat, PitchHz = 440, DecayMs = 390, PitchEnvAmount = 3, PitchEnvDecayMs = 15, FmRatio = 3.47, FmDepth = 11.5, FmDecayMs = 310, NoiseMix = 0.46, FilterCutoff = 0.76, Drive = 0.52, Level = 0.68, DuckAmount = 0.45 },
            new() { TrackType = DrumTrackType.LowTom, PitchHz = 74, DecayMs = 330, PitchEnvAmount = 22, PitchEnvDecayMs = 65, FmRatio = 1.73, FmDepth = 6.2, FmDecayMs = 140, NoiseMix = 0.08, FilterCutoff = 0.68, Drive = 0.62, Level = 0.82, Pan = -0.22 },
            new() { TrackType = DrumTrackType.HighTom, PitchHz = 145, DecayMs = 270, PitchEnvAmount = 20, PitchEnvDecayMs = 55, FmRatio = 1.73, FmDepth = 6.8, FmDecayMs = 120, NoiseMix = 0.08, FilterCutoff = 0.72, Drive = 0.60, Level = 0.80, Pan = 0.22 },
            new() { TrackType = DrumTrackType.Rim, PitchHz = 380, DecayMs = 95, PitchEnvAmount = 14, PitchEnvDecayMs = 16, FmRatio = 2.83, FmDepth = 9.2, FmDecayMs = 68, NoiseMix = 0.18, FilterCutoff = 0.70, Drive = 0.65, Level = 0.78 },
            new() { TrackType = DrumTrackType.Cowbell, PitchHz = 490, DecayMs = 380, PitchEnvAmount = 2, PitchEnvDecayMs = 18, FmRatio = 2.13, FmDepth = 9.6, FmDecayMs = 280, NoiseMix = 0.06, FilterCutoff = 0.72, Drive = 0.64, Level = 0.70, Pan = 0.25 },
            new() { TrackType = DrumTrackType.FmPerc, PitchHz = 260, DecayMs = 280, PitchEnvAmount = 30, PitchEnvDecayMs = 85, FmRatio = 3.89, FmDepth = 10.5, FmDecayMs = 210, NoiseMix = 0.12, FilterCutoff = 0.76, Drive = 0.70, Level = 0.76, Pan = -0.25, DuckAmount = 0.30 }
        ]
    };

    public static DrumKit CreateMinimalDeep() => new()
    {
        Name = "Minimal Deep",
        Description = "Tight subby FM kick with delicate woody clicks and hypnotic blips.",
        Voices =
        [
            new() { TrackType = DrumTrackType.Kick, PitchHz = 48, DecayMs = 290, PitchEnvAmount = 24, PitchEnvDecayMs = 36, FmRatio = 1.0, FmDepth = 0.9, FmDecayMs = 20, NoiseMix = 0.01, FilterCutoff = 0.58, Drive = 0.18, Level = 0.94 },
            new() { TrackType = DrumTrackType.Snare, PitchHz = 210, DecayMs = 125, PitchEnvAmount = 10, PitchEnvDecayMs = 16, FmRatio = 2.25, FmDepth = 2.2, FmDecayMs = 40, NoiseMix = 0.42, FilterCutoff = 0.64, Drive = 0.12, Level = 0.76 },
            new() { TrackType = DrumTrackType.Clap, PitchHz = 460, DecayMs = 140, PitchEnvAmount = 4, PitchEnvDecayMs = 12, FmRatio = 2.61, FmDepth = 2.8, FmDecayMs = 35, NoiseMix = 0.65, FilterCutoff = 0.60, Drive = 0.12, Level = 0.72 },
            new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 640, DecayMs = 32, PitchEnvAmount = 1, PitchEnvDecayMs = 6, FmRatio = 2.93, FmDepth = 6.2, FmDecayMs = 25, NoiseMix = 0.25, FilterCutoff = 0.85, Drive = 0.08, Level = 0.66, Pan = -0.15 },
            new() { TrackType = DrumTrackType.OpenHat, PitchHz = 640, DecayMs = 195, PitchEnvAmount = 1, PitchEnvDecayMs = 8, FmRatio = 2.93, FmDepth = 6.5, FmDecayMs = 150, NoiseMix = 0.28, FilterCutoff = 0.84, Drive = 0.08, Level = 0.60, Pan = 0.15, DuckAmount = 0.25 },
            new() { TrackType = DrumTrackType.LowTom, PitchHz = 82, DecayMs = 220, PitchEnvAmount = 12, PitchEnvDecayMs = 45, FmRatio = 1.0, FmDepth = 1.4, FmDecayMs = 60, NoiseMix = 0.0, FilterCutoff = 0.62, Drive = 0.12, Level = 0.76, Pan = -0.20 },
            new() { TrackType = DrumTrackType.HighTom, PitchHz = 155, DecayMs = 165, PitchEnvAmount = 10, PitchEnvDecayMs = 35, FmRatio = 1.0, FmDepth = 1.6, FmDecayMs = 50, NoiseMix = 0.0, FilterCutoff = 0.66, Drive = 0.12, Level = 0.74, Pan = 0.20 },
            new() { TrackType = DrumTrackType.Rim, PitchHz = 540, DecayMs = 28, PitchEnvAmount = 8, PitchEnvDecayMs = 6, FmRatio = 2.0, FmDepth = 3.4, FmDecayMs = 14, NoiseMix = 0.06, FilterCutoff = 0.76, Drive = 0.14, Level = 0.74, Pan = 0.12 },
            new() { TrackType = DrumTrackType.Cowbell, PitchHz = 620, DecayMs = 140, PitchEnvAmount = 0, PitchEnvDecayMs = 8, FmRatio = 1.5, FmDepth = 3.2, FmDecayMs = 95, NoiseMix = 0.0, FilterCutoff = 0.72, Drive = 0.10, Level = 0.62, Pan = -0.18 },
            new() { TrackType = DrumTrackType.FmPerc, PitchHz = 380, DecayMs = 110, PitchEnvAmount = 18, PitchEnvDecayMs = 32, FmRatio = 2.75, FmDepth = 4.0, FmDecayMs = 65, NoiseMix = 0.02, FilterCutoff = 0.78, Drive = 0.14, Level = 0.70, Pan = 0.25 }
        ]
    };
}
