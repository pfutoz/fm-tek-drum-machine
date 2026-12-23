using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Core.Presets;

public sealed record VoicePresetItem(string Name, DrumVoiceParams Params);

public static class BuiltInVoicePresets
{
    private static readonly Dictionary<DrumTrackType, IReadOnlyList<VoicePresetItem>> _byTrack = new()
    {
        [DrumTrackType.Kick] =
        [
            new("Cyber Punch", new() { TrackType = DrumTrackType.Kick, PitchHz = 46, DecayMs = 360, PitchEnvAmount = 38, PitchEnvDecayMs = 28, FmRatio = 1.5, FmDepth = 3.2, FmDecayMs = 22, NoiseMix = 0.02, FilterCutoff = 0.68, Drive = 0.52, Level = 0.96 }),
            new("Berlin Rumble", new() { TrackType = DrumTrackType.Kick, PitchHz = 43, DecayMs = 460, PitchEnvAmount = 34, PitchEnvDecayMs = 36, FmRatio = 1.25, FmDepth = 2.6, FmDecayMs = 42, NoiseMix = 0.04, FilterCutoff = 0.56, Drive = 0.68, Level = 0.96 }),
            new("Sub Laser", new() { TrackType = DrumTrackType.Kick, PitchHz = 48, DecayMs = 310, PitchEnvAmount = 44, PitchEnvDecayMs = 22, FmRatio = 2.0, FmDepth = 4.5, FmDecayMs = 18, NoiseMix = 0.01, FilterCutoff = 0.78, Drive = 0.38, Level = 0.94 }),
            new("Industrial Slam", new() { TrackType = DrumTrackType.Kick, PitchHz = 45, DecayMs = 430, PitchEnvAmount = 40, PitchEnvDecayMs = 48, FmRatio = 1.37, FmDepth = 5.2, FmDecayMs = 52, NoiseMix = 0.07, FilterCutoff = 0.64, Drive = 0.85, Level = 0.96 }),
            new("Detroit 909-FM", new() { TrackType = DrumTrackType.Kick, PitchHz = 54, DecayMs = 290, PitchEnvAmount = 30, PitchEnvDecayMs = 30, FmRatio = 1.0, FmDepth = 1.9, FmDecayMs = 20, NoiseMix = 0.03, FilterCutoff = 0.74, Drive = 0.34, Level = 0.94 }),
            new("Deep Minimal", new() { TrackType = DrumTrackType.Kick, PitchHz = 47, DecayMs = 270, PitchEnvAmount = 22, PitchEnvDecayMs = 32, FmRatio = 1.0, FmDepth = 0.8, FmDecayMs = 18, NoiseMix = 0.0, FilterCutoff = 0.52, Drive = 0.16, Level = 0.94 }),
            new("MD Crunchy Kick", new() { TrackType = DrumTrackType.Kick, PitchHz = 60, DecayMs = 210, PitchEnvAmount = 36, PitchEnvDecayMs = 26, FmRatio = 1.0, FmDepth = 4.8, FmDecayMs = 25, NoiseMix = 0.05, FilterCutoff = 0.72, Drive = 0.60, Level = 0.92 })
        ],
        [DrumTrackType.Snare] =
        [
            new("Plasma Snare", new() { TrackType = DrumTrackType.Snare, PitchHz = 195, DecayMs = 175, PitchEnvAmount = 18, PitchEnvDecayMs = 18, FmRatio = 3.14, FmDepth = 5.4, FmDecayMs = 55, NoiseMix = 0.56, FilterCutoff = 0.72, Drive = 0.38, Level = 0.82 }),
            new("Metallic Snap", new() { TrackType = DrumTrackType.Snare, PitchHz = 230, DecayMs = 145, PitchEnvAmount = 14, PitchEnvDecayMs = 14, FmRatio = 2.71, FmDepth = 7.2, FmDecayMs = 70, NoiseMix = 0.48, FilterCutoff = 0.80, Drive = 0.42, Level = 0.82 }),
            new("Neuro Rim-Snare", new() { TrackType = DrumTrackType.Snare, PitchHz = 280, DecayMs = 130, PitchEnvAmount = 22, PitchEnvDecayMs = 16, FmRatio = 1.618, FmDepth = 6.0, FmDecayMs = 45, NoiseMix = 0.38, FilterCutoff = 0.76, Drive = 0.48, Level = 0.84 }),
            new("DX Electro Tight", new() { TrackType = DrumTrackType.Snare, PitchHz = 215, DecayMs = 150, PitchEnvAmount = 16, PitchEnvDecayMs = 20, FmRatio = 3.5, FmDepth = 4.4, FmDecayMs = 50, NoiseMix = 0.52, FilterCutoff = 0.78, Drive = 0.22, Level = 0.82 }),
            new("Industrial Clang", new() { TrackType = DrumTrackType.Snare, PitchHz = 165, DecayMs = 250, PitchEnvAmount = 12, PitchEnvDecayMs = 26, FmRatio = 2.37, FmDepth = 8.6, FmDecayMs = 120, NoiseMix = 0.62, FilterCutoff = 0.66, Drive = 0.72, Level = 0.84 }),
            new("Glitch Crisp", new() { TrackType = DrumTrackType.Snare, PitchHz = 340, DecayMs = 95, PitchEnvAmount = 24, PitchEnvDecayMs = 12, FmRatio = 4.23, FmDepth = 7.8, FmDecayMs = 35, NoiseMix = 0.45, FilterCutoff = 0.86, Drive = 0.35, Level = 0.80 })
        ],
        [DrumTrackType.Clap] =
        [
            new("Cyber Clap", new() { TrackType = DrumTrackType.Clap, PitchHz = 460, DecayMs = 195, PitchEnvAmount = 8, PitchEnvDecayMs = 14, FmRatio = 3.41, FmDepth = 5.6, FmDecayMs = 50, NoiseMix = 0.76, FilterCutoff = 0.68, Drive = 0.34, Level = 0.78, DuckAmount = 0.18 }),
            new("Laser Burst", new() { TrackType = DrumTrackType.Clap, PitchHz = 620, DecayMs = 160, PitchEnvAmount = 18, PitchEnvDecayMs = 16, FmRatio = 2.73, FmDepth = 7.4, FmDecayMs = 42, NoiseMix = 0.64, FilterCutoff = 0.78, Drive = 0.42, Level = 0.78, DuckAmount = 0.15 }),
            new("Warehouse Snap", new() { TrackType = DrumTrackType.Clap, PitchHz = 380, DecayMs = 240, PitchEnvAmount = 4, PitchEnvDecayMs = 18, FmRatio = 3.17, FmDepth = 4.2, FmDecayMs = 70, NoiseMix = 0.82, FilterCutoff = 0.58, Drive = 0.48, Level = 0.80, DuckAmount = 0.25 }),
            new("Metallic Handclap", new() { TrackType = DrumTrackType.Clap, PitchHz = 510, DecayMs = 175, PitchEnvAmount = 6, PitchEnvDecayMs = 12, FmRatio = 4.61, FmDepth = 8.2, FmDecayMs = 65, NoiseMix = 0.68, FilterCutoff = 0.74, Drive = 0.38, Level = 0.76 }),
            new("Tight Minimal", new() { TrackType = DrumTrackType.Clap, PitchHz = 490, DecayMs = 120, PitchEnvAmount = 3, PitchEnvDecayMs = 10, FmRatio = 2.5, FmDepth = 3.0, FmDecayMs = 30, NoiseMix = 0.70, FilterCutoff = 0.65, Drive = 0.18, Level = 0.74 }),
            new("Lo-Fi YM Clap", new() { TrackType = DrumTrackType.Clap, PitchHz = 390, DecayMs = 165, PitchEnvAmount = 10, PitchEnvDecayMs = 14, FmRatio = 5.21, FmDepth = 6.8, FmDecayMs = 45, NoiseMix = 0.80, FilterCutoff = 0.70, Drive = 0.48, Level = 0.76 })
        ],
        [DrumTrackType.ClosedHat] =
        [
            new("Titanium Tick", new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 620, DecayMs = 44, PitchEnvAmount = 3, PitchEnvDecayMs = 8, FmRatio = 2.93, FmDepth = 8.4, FmDecayMs = 36, NoiseMix = 0.32, FilterCutoff = 0.84, Drive = 0.22, Level = 0.72, Pan = -0.16, DuckAmount = 0.22 }),
            new("Laser Sizzle", new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 820, DecayMs = 58, PitchEnvAmount = 6, PitchEnvDecayMs = 10, FmRatio = 3.73, FmDepth = 10.2, FmDecayMs = 48, NoiseMix = 0.38, FilterCutoff = 0.90, Drive = 0.28, Level = 0.70, Pan = -0.18, DuckAmount = 0.25 }),
            new("909 Metallic FM", new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 540, DecayMs = 52, PitchEnvAmount = 1, PitchEnvDecayMs = 8, FmRatio = 2.73, FmDepth = 7.5, FmDecayMs = 42, NoiseMix = 0.36, FilterCutoff = 0.80, Drive = 0.20, Level = 0.74, Pan = -0.14 }),
            new("Micro Click", new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 920, DecayMs = 24, PitchEnvAmount = 4, PitchEnvDecayMs = 5, FmRatio = 3.14, FmDepth = 6.8, FmDecayMs = 18, NoiseMix = 0.18, FilterCutoff = 0.88, Drive = 0.15, Level = 0.68, Pan = -0.12 }),
            new("Dark Industrial", new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 420, DecayMs = 72, PitchEnvAmount = 2, PitchEnvDecayMs = 12, FmRatio = 3.47, FmDepth = 11.0, FmDecayMs = 60, NoiseMix = 0.44, FilterCutoff = 0.72, Drive = 0.52, Level = 0.72, DuckAmount = 0.32 }),
            new("Crunchy YM Hat", new() { TrackType = DrumTrackType.ClosedHat, PitchHz = 760, DecayMs = 40, PitchEnvAmount = 4, PitchEnvDecayMs = 8, FmRatio = 4.71, FmDepth = 10.5, FmDecayMs = 34, NoiseMix = 0.45, FilterCutoff = 0.86, Drive = 0.36, Level = 0.70 })
        ],
        [DrumTrackType.OpenHat] =
        [
            new("Cyber Shimmer", new() { TrackType = DrumTrackType.OpenHat, PitchHz = 640, DecayMs = 290, PitchEnvAmount = 2, PitchEnvDecayMs = 12, FmRatio = 2.93, FmDepth = 8.8, FmDecayMs = 220, NoiseMix = 0.36, FilterCutoff = 0.84, Drive = 0.22, Level = 0.68, Pan = 0.20, DuckAmount = 0.42 }),
            new("Pump Open Hat", new() { TrackType = DrumTrackType.OpenHat, PitchHz = 560, DecayMs = 360, PitchEnvAmount = 1, PitchEnvDecayMs = 10, FmRatio = 2.73, FmDepth = 8.0, FmDecayMs = 280, NoiseMix = 0.40, FilterCutoff = 0.80, Drive = 0.26, Level = 0.70, Pan = 0.18, DuckAmount = 0.55 }),
            new("Metallic Ride-Hat", new() { TrackType = DrumTrackType.OpenHat, PitchHz = 780, DecayMs = 420, PitchEnvAmount = 0, PitchEnvDecayMs = 10, FmRatio = 3.618, FmDepth = 9.8, FmDecayMs = 340, NoiseMix = 0.24, FilterCutoff = 0.86, Drive = 0.18, Level = 0.66, Pan = 0.24, DuckAmount = 0.35 }),
            new("Bright Air", new() { TrackType = DrumTrackType.OpenHat, PitchHz = 860, DecayMs = 240, PitchEnvAmount = 2, PitchEnvDecayMs = 8, FmRatio = 3.17, FmDepth = 7.4, FmDecayMs = 180, NoiseMix = 0.48, FilterCutoff = 0.92, Drive = 0.12, Level = 0.66, Pan = 0.16, DuckAmount = 0.30 }),
            new("Dark Industrial OH", new() { TrackType = DrumTrackType.OpenHat, PitchHz = 430, DecayMs = 390, PitchEnvAmount = 3, PitchEnvDecayMs = 14, FmRatio = 3.47, FmDepth = 11.4, FmDecayMs = 310, NoiseMix = 0.46, FilterCutoff = 0.74, Drive = 0.54, Level = 0.68, DuckAmount = 0.48 }),
            new("Short Splash", new() { TrackType = DrumTrackType.OpenHat, PitchHz = 700, DecayMs = 155, PitchEnvAmount = 4, PitchEnvDecayMs = 10, FmRatio = 2.83, FmDepth = 8.2, FmDecayMs = 110, NoiseMix = 0.34, FilterCutoff = 0.85, Drive = 0.20, Level = 0.68, Pan = 0.18 })
        ],
        [DrumTrackType.LowTom] =
        [
            new("Techno Rumble Sub", new() { TrackType = DrumTrackType.LowTom, PitchHz = 66, DecayMs = 230, PitchEnvAmount = 14, PitchEnvDecayMs = 45, FmRatio = 1.5, FmDepth = 2.6, FmDecayMs = 80, NoiseMix = 0.02, FilterCutoff = 0.58, Drive = 0.42, Level = 0.82, Pan = -0.18, DuckAmount = 0.50 }),
            new("FM Acid Bass-Tom", new() { TrackType = DrumTrackType.LowTom, PitchHz = 78, DecayMs = 210, PitchEnvAmount = 20, PitchEnvDecayMs = 38, FmRatio = 2.0, FmDepth = 4.6, FmDecayMs = 75, NoiseMix = 0.02, FilterCutoff = 0.72, Drive = 0.48, Level = 0.80, Pan = -0.22, DuckAmount = 0.42 }),
            new("Cyber Bong", new() { TrackType = DrumTrackType.LowTom, PitchHz = 96, DecayMs = 260, PitchEnvAmount = 18, PitchEnvDecayMs = 52, FmRatio = 1.414, FmDepth = 3.8, FmDecayMs = 110, NoiseMix = 0.03, FilterCutoff = 0.76, Drive = 0.30, Level = 0.80, Pan = -0.25 }),
            new("Detroit Low Tom", new() { TrackType = DrumTrackType.LowTom, PitchHz = 105, DecayMs = 240, PitchEnvAmount = 24, PitchEnvDecayMs = 64, FmRatio = 1.0, FmDepth = 2.0, FmDecayMs = 85, NoiseMix = 0.0, FilterCutoff = 0.82, Drive = 0.18, Level = 0.78, Pan = -0.28 }),
            new("Metallic Sub", new() { TrackType = DrumTrackType.LowTom, PitchHz = 72, DecayMs = 320, PitchEnvAmount = 16, PitchEnvDecayMs = 60, FmRatio = 1.73, FmDepth = 6.2, FmDecayMs = 140, NoiseMix = 0.06, FilterCutoff = 0.66, Drive = 0.60, Level = 0.80, Pan = -0.20, DuckAmount = 0.45 }),
            new("Punchy Conga", new() { TrackType = DrumTrackType.LowTom, PitchHz = 122, DecayMs = 185, PitchEnvAmount = 12, PitchEnvDecayMs = 32, FmRatio = 1.5, FmDepth = 2.2, FmDecayMs = 55, NoiseMix = 0.02, FilterCutoff = 0.74, Drive = 0.22, Level = 0.78, Pan = -0.22 })
        ],
        [DrumTrackType.HighTom] =
        [
            new("Sci-Fi Blip Tom", new() { TrackType = DrumTrackType.HighTom, PitchHz = 195, DecayMs = 175, PitchEnvAmount = 22, PitchEnvDecayMs = 35, FmRatio = 2.5, FmDepth = 4.4, FmDecayMs = 70, NoiseMix = 0.02, FilterCutoff = 0.82, Drive = 0.30, Level = 0.76, Pan = 0.24, DuckAmount = 0.25 }),
            new("FM Hollow", new() { TrackType = DrumTrackType.HighTom, PitchHz = 165, DecayMs = 210, PitchEnvAmount = 16, PitchEnvDecayMs = 45, FmRatio = 1.414, FmDepth = 3.2, FmDecayMs = 85, NoiseMix = 0.03, FilterCutoff = 0.76, Drive = 0.24, Level = 0.78, Pan = 0.25 }),
            new("Laser Tom", new() { TrackType = DrumTrackType.HighTom, PitchHz = 240, DecayMs = 160, PitchEnvAmount = 36, PitchEnvDecayMs = 42, FmRatio = 2.0, FmDepth = 5.2, FmDecayMs = 65, NoiseMix = 0.01, FilterCutoff = 0.86, Drive = 0.32, Level = 0.76, Pan = 0.28 }),
            new("Woodblock FM", new() { TrackType = DrumTrackType.HighTom, PitchHz = 310, DecayMs = 85, PitchEnvAmount = 6, PitchEnvDecayMs = 14, FmRatio = 2.0, FmDepth = 3.4, FmDecayMs = 28, NoiseMix = 0.02, FilterCutoff = 0.80, Drive = 0.20, Level = 0.76, Pan = 0.22 }),
            new("Electro High", new() { TrackType = DrumTrackType.HighTom, PitchHz = 210, DecayMs = 185, PitchEnvAmount = 22, PitchEnvDecayMs = 55, FmRatio = 1.0, FmDepth = 2.4, FmDecayMs = 70, NoiseMix = 0.0, FilterCutoff = 0.85, Drive = 0.16, Level = 0.76, Pan = 0.30 }),
            new("Resonant Ping", new() { TrackType = DrumTrackType.HighTom, PitchHz = 275, DecayMs = 140, PitchEnvAmount = 10, PitchEnvDecayMs = 24, FmRatio = 3.0, FmDepth = 6.0, FmDecayMs = 55, NoiseMix = 0.02, FilterCutoff = 0.78, Drive = 0.36, Level = 0.74, Pan = 0.26 })
        ],
        [DrumTrackType.Rim] =
        [
            new("Quantum Click", new() { TrackType = DrumTrackType.Rim, PitchHz = 580, DecayMs = 42, PitchEnvAmount = 16, PitchEnvDecayMs = 8, FmRatio = 2.756, FmDepth = 6.8, FmDecayMs = 20, NoiseMix = 0.10, FilterCutoff = 0.82, Drive = 0.38, Level = 0.76, Pan = -0.14 }),
            new("Glass Rim", new() { TrackType = DrumTrackType.Rim, PitchHz = 740, DecayMs = 68, PitchEnvAmount = 8, PitchEnvDecayMs = 10, FmRatio = 3.414, FmDepth = 5.2, FmDecayMs = 42, NoiseMix = 0.04, FilterCutoff = 0.88, Drive = 0.20, Level = 0.74, Pan = 0.16 }),
            new("Woody FM", new() { TrackType = DrumTrackType.Rim, PitchHz = 490, DecayMs = 36, PitchEnvAmount = 10, PitchEnvDecayMs = 8, FmRatio = 2.0, FmDepth = 4.0, FmDecayMs = 16, NoiseMix = 0.08, FilterCutoff = 0.76, Drive = 0.22, Level = 0.76 }),
            new("Metallic Sidestick", new() { TrackType = DrumTrackType.Rim, PitchHz = 420, DecayMs = 92, PitchEnvAmount = 14, PitchEnvDecayMs = 14, FmRatio = 2.83, FmDepth = 9.0, FmDecayMs = 64, NoiseMix = 0.16, FilterCutoff = 0.74, Drive = 0.58, Level = 0.78 }),
            new("Cyber Knock", new() { TrackType = DrumTrackType.Rim, PitchHz = 640, DecayMs = 52, PitchEnvAmount = 22, PitchEnvDecayMs = 10, FmRatio = 1.618, FmDepth = 7.4, FmDecayMs = 24, NoiseMix = 0.06, FilterCutoff = 0.80, Drive = 0.42, Level = 0.76, Pan = -0.18 }),
            new("Micro Perc", new() { TrackType = DrumTrackType.Rim, PitchHz = 860, DecayMs = 24, PitchEnvAmount = 12, PitchEnvDecayMs = 6, FmRatio = 3.0, FmDepth = 5.5, FmDecayMs = 12, NoiseMix = 0.05, FilterCutoff = 0.86, Drive = 0.25, Level = 0.72 })
        ],
        [DrumTrackType.Cowbell] =
        [
            new("Cyber Bell", new() { TrackType = DrumTrackType.Cowbell, PitchHz = 580, DecayMs = 220, PitchEnvAmount = 2, PitchEnvDecayMs = 12, FmRatio = 1.618, FmDepth = 6.2, FmDecayMs = 160, NoiseMix = 0.02, FilterCutoff = 0.78, Drive = 0.30, Level = 0.66, Pan = 0.24, DuckAmount = 0.25 }),
            new("Sonar Ping", new() { TrackType = DrumTrackType.Cowbell, PitchHz = 720, DecayMs = 340, PitchEnvAmount = 0, PitchEnvDecayMs = 10, FmRatio = 2.414, FmDepth = 3.8, FmDecayMs = 240, NoiseMix = 0.0, FilterCutoff = 0.84, Drive = 0.15, Level = 0.64, Pan = 0.28, DuckAmount = 0.30 }),
            new("Acid Cowbell", new() { TrackType = DrumTrackType.Cowbell, PitchHz = 540, DecayMs = 260, PitchEnvAmount = 1, PitchEnvDecayMs = 10, FmRatio = 1.498, FmDepth = 5.4, FmDecayMs = 190, NoiseMix = 0.02, FilterCutoff = 0.74, Drive = 0.32, Level = 0.70, Pan = 0.20 }),
            new("FM Gamelan", new() { TrackType = DrumTrackType.Cowbell, PitchHz = 460, DecayMs = 390, PitchEnvAmount = 3, PitchEnvDecayMs = 16, FmRatio = 2.756, FmDepth = 7.6, FmDecayMs = 280, NoiseMix = 0.02, FilterCutoff = 0.80, Drive = 0.24, Level = 0.66, Pan = -0.22 }),
            new("Industrial Anvil", new() { TrackType = DrumTrackType.Cowbell, PitchHz = 490, DecayMs = 360, PitchEnvAmount = 2, PitchEnvDecayMs = 18, FmRatio = 2.13, FmDepth = 9.8, FmDecayMs = 260, NoiseMix = 0.06, FilterCutoff = 0.72, Drive = 0.66, Level = 0.70, Pan = 0.25 }),
            new("Crystal Chime", new() { TrackType = DrumTrackType.Cowbell, PitchHz = 880, DecayMs = 310, PitchEnvAmount = 0, PitchEnvDecayMs = 8, FmRatio = 3.5, FmDepth = 4.6, FmDecayMs = 210, NoiseMix = 0.0, FilterCutoff = 0.90, Drive = 0.10, Level = 0.62, Pan = 0.30 })
        ],
        [DrumTrackType.FmPerc] =
        [
            new("Hyper Zap", new() { TrackType = DrumTrackType.FmPerc, PitchHz = 290, DecayMs = 145, PitchEnvAmount = 36, PitchEnvDecayMs = 48, FmRatio = 3.1415, FmDepth = 7.4, FmDecayMs = 95, NoiseMix = 0.03, FilterCutoff = 0.84, Drive = 0.38, Level = 0.74, Pan = -0.24, DuckAmount = 0.28 }),
            new("Modulated Bleep", new() { TrackType = DrumTrackType.FmPerc, PitchHz = 440, DecayMs = 120, PitchEnvAmount = 18, PitchEnvDecayMs = 28, FmRatio = 2.756, FmDepth = 6.2, FmDecayMs = 75, NoiseMix = 0.01, FilterCutoff = 0.86, Drive = 0.28, Level = 0.74, Pan = 0.22, DuckAmount = 0.22 }),
            new("Alien Pluck", new() { TrackType = DrumTrackType.FmPerc, PitchHz = 220, DecayMs = 190, PitchEnvAmount = 24, PitchEnvDecayMs = 65, FmRatio = 4.236, FmDepth = 8.8, FmDecayMs = 130, NoiseMix = 0.04, FilterCutoff = 0.78, Drive = 0.42, Level = 0.74, Pan = -0.28, DuckAmount = 0.30 }),
            new("FM Laser Sweep", new() { TrackType = DrumTrackType.FmPerc, PitchHz = 360, DecayMs = 175, PitchEnvAmount = 46, PitchEnvDecayMs = 62, FmRatio = 2.0, FmDepth = 5.5, FmDecayMs = 110, NoiseMix = 0.0, FilterCutoff = 0.90, Drive = 0.30, Level = 0.74, Pan = -0.20 }),
            new("Metallic Glitch", new() { TrackType = DrumTrackType.FmPerc, PitchHz = 520, DecayMs = 95, PitchEnvAmount = 28, PitchEnvDecayMs = 24, FmRatio = 3.89, FmDepth = 10.6, FmDecayMs = 70, NoiseMix = 0.08, FilterCutoff = 0.84, Drive = 0.56, Level = 0.74, Pan = 0.26 }),
            new("Techno Chord Stab", new() { TrackType = DrumTrackType.FmPerc, PitchHz = 185, DecayMs = 230, PitchEnvAmount = 4, PitchEnvDecayMs = 18, FmRatio = 1.5, FmDepth = 4.2, FmDecayMs = 140, NoiseMix = 0.02, FilterCutoff = 0.68, Drive = 0.46, Level = 0.76, Pan = -0.18, DuckAmount = 0.38 }),
            new("Robot Chirp", new() { TrackType = DrumTrackType.FmPerc, PitchHz = 610, DecayMs = 110, PitchEnvAmount = 32, PitchEnvDecayMs = 34, FmRatio = 1.618, FmDepth = 9.0, FmDecayMs = 60, NoiseMix = 0.02, FilterCutoff = 0.88, Drive = 0.36, Level = 0.72, Pan = 0.20 })
        ]
    };

    public static IReadOnlyList<VoicePresetItem> GetForTrack(DrumTrackType trackType) => _byTrack[trackType];
}
