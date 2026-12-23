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
        DrumTrackType.Kick => "#FF6B35",
        DrumTrackType.Snare => "#F7B801",
        DrumTrackType.Clap => "#F18701",
        DrumTrackType.ClosedHat => "#00D9A6",
        DrumTrackType.OpenHat => "#00B4D8",
        DrumTrackType.LowTom => "#7B61FF",
        DrumTrackType.HighTom => "#9D7BFF",
        DrumTrackType.Rim => "#E056FD",
        DrumTrackType.Cowbell => "#FF5D8F",
        DrumTrackType.FmPerc => "#38BDF8",
        _ => "#FFFFFF"
    };
}
