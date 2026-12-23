using FmDrumMachine.Core.Dx7;
using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Core.Presets;

public static class BuiltInKits
{
    private static readonly Dx7Cartridge FactoryCart = BuiltInDx7Cartridge.Create();

    public static IReadOnlyList<DrumKit> All { get; } =
    [
        CreateCyberTechnoDx7(),
        CreateDetroitElectroDx7(),
        CreateIndustrialMetalDx7(),
        CreateMinimalDeepDx7()
    ];

    private static DrumVoiceParams MakeVoice(
        DrumTrackType track,
        int patchIndex,
        int midiNote,
        double gateMs,
        double level = 0.85,
        double pan = 0.0,
        double drive = 0.18,
        double duck = 0.0,
        double modScale = 1.0,
        double egSpeed = 1.0)
    {
        return new DrumVoiceParams
        {
            TrackType = track,
            SourceMode = VoiceSourceMode.FmSynth,
            Dx7 = FactoryCart.Patches[patchIndex].Clone(),
            TriggerMidiNote = midiNote,
            GateMs = gateMs,
            Level = level,
            Pan = pan,
            Drive = drive,
            DuckAmount = duck,
            ModDepthScale = modScale,
            EgSpeedScale = egSpeed
        };
    }

    public static DrumKit CreateCyberTechnoDx7() => new()
    {
        Name = "Cyber Techno DX7",
        Description = "6-Op DX7 futuristic techno kit with sub kick, metallic fixed-Hz hats, rolling sub-tom, and hyper zap.",
        Voices =
        [
            MakeVoice(DrumTrackType.Kick,      0,  31, 220, level: 0.96, drive: 0.40), // CYBER KICK (G1)
            MakeVoice(DrumTrackType.Snare,     4,  52, 130, level: 0.84, drive: 0.25), // PLASMA SD
            MakeVoice(DrumTrackType.Clap,      7,  58, 150, level: 0.80, drive: 0.22, duck: 0.15), // CYBER CLAP
            MakeVoice(DrumTrackType.ClosedHat, 9,  60,  55, level: 0.74, pan: -0.16, drive: 0.15, duck: 0.22), // TITAN CH
            MakeVoice(DrumTrackType.OpenHat,   11, 60, 260, level: 0.70, pan:  0.20, drive: 0.15, duck: 0.42), // CYBER OH
            MakeVoice(DrumTrackType.LowTom,    13, 38, 190, level: 0.82, pan: -0.18, drive: 0.30, duck: 0.48), // RUMBLE TOM
            MakeVoice(DrumTrackType.HighTom,   16, 55, 140, level: 0.78, pan:  0.24, drive: 0.20, duck: 0.22), // DX HI TOM
            MakeVoice(DrumTrackType.Rim,       18, 64,  65, level: 0.76, pan: -0.14, drive: 0.22), // QUANTUM RM
            MakeVoice(DrumTrackType.Cowbell,   20, 67, 190, level: 0.68, pan:  0.24, drive: 0.20, duck: 0.25), // CYBER BELL
            MakeVoice(DrumTrackType.FmPerc,    23, 57, 140, level: 0.76, pan: -0.22, drive: 0.28, duck: 0.28)  // HYPER ZAP
        ]
    };

    public static DrumKit CreateDetroitElectroDx7() => new()
    {
        Name = "Detroit Electro DX7",
        Description = "Classic 80s/90s DX7 electro kit with 909-FM kick, tight snap snare, slap FM bass, and laser sweeps.",
        Voices =
        [
            MakeVoice(DrumTrackType.Kick,      2,  33, 200, level: 0.95, drive: 0.28), // 909 FM BD
            MakeVoice(DrumTrackType.Snare,     5,  55, 120, level: 0.84, drive: 0.20), // DX SNAP SD
            MakeVoice(DrumTrackType.Clap,      8,  60, 140, level: 0.78, drive: 0.18), // NOISE CLAP
            MakeVoice(DrumTrackType.ClosedHat, 10, 60,  48, level: 0.72, pan: -0.18, drive: 0.12), // LASER CH
            MakeVoice(DrumTrackType.OpenHat,   12, 60, 280, level: 0.68, pan:  0.18, drive: 0.12, duck: 0.30), // METAL RIDE
            MakeVoice(DrumTrackType.LowTom,    17, 36, 180, level: 0.80, pan: -0.22, drive: 0.22, duck: 0.35), // SLAP FM BS
            MakeVoice(DrumTrackType.HighTom,   15, 50, 150, level: 0.78, pan:  0.26, drive: 0.18), // DX LOW TOM
            MakeVoice(DrumTrackType.Rim,       19, 66,  75, level: 0.74, pan:  0.14, drive: 0.15), // GLASS RIM
            MakeVoice(DrumTrackType.Cowbell,   21, 64, 240, level: 0.70, pan:  0.22, drive: 0.16), // TUBULAR BL
            MakeVoice(DrumTrackType.FmPerc,    25, 60, 160, level: 0.76, pan: -0.24, drive: 0.22)  // LASER SWP
        ]
    };

    public static DrumKit CreateIndustrialMetalDx7() => new()
    {
        Name = "Industrial Metal DX7",
        Description = "Heavy feedback-driven DX7 metal clangs, distorted kick, and harsh glitch percussion.",
        Voices =
        [
            MakeVoice(DrumTrackType.Kick,      3,  30, 260, level: 0.96, drive: 0.65, modScale: 1.25), // METAL KICK
            MakeVoice(DrumTrackType.Snare,     6,  50, 160, level: 0.86, drive: 0.50, modScale: 1.20), // NEURO RIM
            MakeVoice(DrumTrackType.Clap,      8,  56, 190, level: 0.80, drive: 0.45, duck: 0.25), // NOISE CLAP
            MakeVoice(DrumTrackType.ClosedHat, 10, 60,  65, level: 0.74, drive: 0.38, duck: 0.30), // LASER CH
            MakeVoice(DrumTrackType.OpenHat,   12, 60, 320, level: 0.70, drive: 0.42, duck: 0.45), // METAL RIDE
            MakeVoice(DrumTrackType.LowTom,    14, 36, 210, level: 0.84, pan: -0.20, drive: 0.52, duck: 0.45), // ACID SUB
            MakeVoice(DrumTrackType.HighTom,   27, 57, 130, level: 0.80, pan:  0.22, drive: 0.48), // GLITCH PRC
            MakeVoice(DrumTrackType.Rim,       29, 62, 160, level: 0.78, drive: 0.52), // ANVIL CLNG
            MakeVoice(DrumTrackType.Cowbell,   22, 60, 260, level: 0.72, pan:  0.24, drive: 0.45), // GAMELAN FM
            MakeVoice(DrumTrackType.FmPerc,    24, 58, 170, level: 0.78, pan: -0.24, drive: 0.50, duck: 0.30)  // ALIEN BEEP
        ]
    };

    public static DrumKit CreateMinimalDeepDx7() => new()
    {
        Name = "Minimal Deep DX7",
        Description = "Tight subby DX7 kick with hypnotic sonar pings, chord stabs, and classic DX electric tones.",
        Voices =
        [
            MakeVoice(DrumTrackType.Kick,      1,  31, 210, level: 0.95, drive: 0.18, modScale: 0.85), // DX SUB BD
            MakeVoice(DrumTrackType.Snare,     5,  54, 105, level: 0.78, drive: 0.12, egSpeed: 1.35), // DX SNAP SD
            MakeVoice(DrumTrackType.Clap,      7,  60, 115, level: 0.74, drive: 0.12, egSpeed: 1.30), // CYBER CLAP
            MakeVoice(DrumTrackType.ClosedHat, 9,  60,  36, level: 0.68, pan: -0.14, drive: 0.08, egSpeed: 1.40), // TITAN CH
            MakeVoice(DrumTrackType.OpenHat,   11, 60, 180, level: 0.64, pan:  0.16, drive: 0.08, duck: 0.30), // CYBER OH
            MakeVoice(DrumTrackType.LowTom,    31, 36, 170, level: 0.78, pan: -0.18, drive: 0.15, duck: 0.40), // LATELY BS
            MakeVoice(DrumTrackType.HighTom,   30, 60, 150, level: 0.74, pan:  0.22, drive: 0.08, egSpeed: 1.30), // DX E.PIANO
            MakeVoice(DrumTrackType.Rim,       19, 68,  48, level: 0.74, pan:  0.12, drive: 0.12, egSpeed: 1.40), // GLASS RIM
            MakeVoice(DrumTrackType.Cowbell,   28, 69, 200, level: 0.66, pan: -0.18, drive: 0.10, duck: 0.25), // SONAR PING
            MakeVoice(DrumTrackType.FmPerc,    26, 52, 160, level: 0.74, pan:  0.24, drive: 0.18, duck: 0.32)  // TECHNO STB
        ]
    };
}
