namespace FmDrumMachine.Core.Models;

public enum DrumTrackType
{
    Kick = 0,
    Snare = 1,
    Clap = 2,
    ClosedHat = 3,
    OpenHat = 4,
    LowTom = 5,
    HighTom = 6,
    Rim = 7,
    Cowbell = 8,
    FmPerc = 9
}

public enum VoiceSourceMode
{
    FmSynth = 0,
    Sample = 1,
    Hybrid = 2
}

public static class DrumTrackInfo
{
    public const int TrackCount = 10;

    public static string GetShortName(DrumTrackType type) => type switch
    {
        DrumTrackType.Kick => "BD",
        DrumTrackType.Snare => "SD",
        DrumTrackType.Clap => "CP",
        DrumTrackType.ClosedHat => "CH",
        DrumTrackType.OpenHat => "OH",
        DrumTrackType.LowTom => "LT",
        DrumTrackType.HighTom => "HT",
        DrumTrackType.Rim => "RM",
        DrumTrackType.Cowbell => "CB",
        DrumTrackType.FmPerc => "PC",
        _ => "??"
    };

    public static string GetDisplayName(DrumTrackType type) => type switch
    {
        DrumTrackType.Kick => "FM Kick",
        DrumTrackType.Snare => "FM Snare",
        DrumTrackType.Clap => "FM Clap",
        DrumTrackType.ClosedHat => "Closed Hat",
        DrumTrackType.OpenHat => "Open Hat",
        DrumTrackType.LowTom => "FM Low Tom",
        DrumTrackType.HighTom => "FM High Tom",
        DrumTrackType.Rim => "FM Rim / Wood",
        DrumTrackType.Cowbell => "FM Bell / Cowbell",
        DrumTrackType.FmPerc => "FM Perc / Zap",
        _ => type.ToString()
    };

    public static string GetAccentHex(DrumTrackType type) => type switch
    {
        DrumTrackType.Kick => "#FF3B30",       // Apple System Red
        DrumTrackType.Snare => "#FF9500",      // Apple System Orange
        DrumTrackType.Clap => "#D97706",       // Warm Amber
        DrumTrackType.ClosedHat => "#34C759",  // Apple System Green
        DrumTrackType.OpenHat => "#00A3A3",    // Apple System Teal
        DrumTrackType.LowTom => "#007AFF",     // Apple System Blue
        DrumTrackType.HighTom => "#5856D6",    // Apple System Indigo
        DrumTrackType.Rim => "#AF52DE",        // Apple System Purple
        DrumTrackType.Cowbell => "#FF2D55",    // Apple System Pink
        DrumTrackType.FmPerc => "#32ADE6",     // Apple System Cyan
        _ => "#007AFF"
    };
}
