using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Core.Presets;

public static class BuiltInPatterns
{
    public static IReadOnlyList<DrumPattern> All { get; } =
    [
        CreateCyberneticGroove(),
        CreateBerlinRumbleTechno(),
        CreateDetroitElectroDrive(),
        CreateHardAcidIndustrial(),
        CreateMinimalHypnotic(),
        CreateBreakbeatJungle(),
        CreateHouseGroove(),
        CreateUkGarage2Step(),
        CreateTrapHalftime(),
        CreateIdmGlitchFm(),
        CreateEmptyInit()
    ];

    /// <summary>
    /// Helper: parses a 16 or 32 char pattern string (spaces ignored for readability).
    /// '.' = Off, 'g' = Ghost(1), 'x' = Normal(2), 'X' = Accent(3), 'r' = Roll(2x), 'R' = Roll(3x)
    /// </summary>
    private static void SetTrack(DrumPattern p, DrumTrackType track, string notation, int probability = 100)
    {
        string clean = notation.Replace(" ", "");
        int t = (int)track;
        for (int i = 0; i < clean.Length && i < DrumPattern.MaxSteps; i++)
        {
            char c = clean[i];
            var cell = p.Tracks[t][i];
            cell.Probability = probability;
            cell.SubSteps = 1;
            cell.Velocity = c switch
            {
                'g' => 1,
                'x' => 2,
                'X' => 3,
                'r' => 2,
                'R' => 3,
                _ => 0
            };
            if (c == 'r') cell.SubSteps = 2;
            if (c == 'R') cell.SubSteps = 3;
        }
    }

    /// <summary>
    /// Default Pattern: 32-step (2-bar) futuristic driving techno with rolling sub-tom,
    /// push-pull swung hats, polyrhythmic FM percs, and bar-2 turnaround fill.
    /// </summary>
    private static DrumPattern CreateCyberneticGroove()
    {
        var p = new DrumPattern { Name = "Cybernetic Groove (Default)", Genre = "Cyber Techno", Bpm = 134, SwingPercent = 16, StepCount = 32 };
        SetTrack(p, DrumTrackType.Kick,      "X... X... X... X..g  X... X... X... X.g.");
        SetTrack(p, DrumTrackType.Snare,     ".... g... .... x..g  .... g... .... x.r.");
        SetTrack(p, DrumTrackType.Clap,      ".... X... .... X...  .... X... .... X..g");
        SetTrack(p, DrumTrackType.ClosedHat, "g.x. g.x. g.x. g.xr  g.x. g.x. g.x. x.r.");
        SetTrack(p, DrumTrackType.OpenHat,   "..X. ..x. ..X. ..x.  ..X. ..x. ..X. ..g.");
        SetTrack(p, DrumTrackType.LowTom,    "..g. .x.g ..g. .x..  ..g. .x.g ..x. .g..");
        SetTrack(p, DrumTrackType.HighTom,   ".... .... ...g ....  .... ...x .... .g..", 90);
        SetTrack(p, DrumTrackType.Rim,       "...x ..g. ..x. ...g  ...x ..g. .x.. ..g.");
        SetTrack(p, DrumTrackType.Cowbell,   ".... ..g. .... .x..  .... ..g. ...x ....", 85);
        SetTrack(p, DrumTrackType.FmPerc,    ".g.. ..x. .g.. x..g  .g.. ..x. .r.. x.R.", 90);
        return p;
    }

    private static DrumPattern CreateBerlinRumbleTechno()
    {
        var p = new DrumPattern { Name = "Berlin Rumble Techno", Genre = "Peak Techno", Bpm = 138, SwingPercent = 10, StepCount = 32 };
        SetTrack(p, DrumTrackType.Kick,      "X... X... X... X...  X... X... X..g X...");
        SetTrack(p, DrumTrackType.Clap,      ".... X... .... X...  .... X... .... X.g.");
        SetTrack(p, DrumTrackType.ClosedHat, "x.gx x.gx x.gx x.gr  x.gx x.gx x.gx x.xr");
        SetTrack(p, DrumTrackType.OpenHat,   "..X. ..X. ..X. ..X.  ..X. ..X. ..X. ..X.");
        SetTrack(p, DrumTrackType.LowTom,    ".g.x .g.x .g.x .g.x  .g.x .g.x .g.x .x.g");
        SetTrack(p, DrumTrackType.Rim,       "..g. ...x ..g. ...x  ..g. ...x .g.. ..x.");
        SetTrack(p, DrumTrackType.FmPerc,    "...x ..g. .... x...  ...x ..g. .x.. ..r.", 85);
        return p;
    }

    private static DrumPattern CreateDetroitElectroDrive()
    {
        var p = new DrumPattern { Name = "Detroit Electro Drive", Genre = "Electro", Bpm = 126, SwingPercent = 14, StepCount = 32 };
        SetTrack(p, DrumTrackType.Kick,      "X... ..X. ..X. ....  X... ..X. ..X. ..g.");
        SetTrack(p, DrumTrackType.Snare,     ".... X... .... X..g  .... X... .... X.r.");
        SetTrack(p, DrumTrackType.Clap,      ".... x... .... X...  .... x... .... X...");
        SetTrack(p, DrumTrackType.ClosedHat, "x.gx x.gx x.gx x.gr  x.gx x.gx x.gx x.R.");
        SetTrack(p, DrumTrackType.OpenHat,   "..x. .... .... ..x.  ..x. .... .... ..x.");
        SetTrack(p, DrumTrackType.Cowbell,   "X..x ..x. ..x. .x..  X..x ..x. .x.. x...");
        SetTrack(p, DrumTrackType.LowTom,    ".... .... .... .x..  .... .... ...x ..x.");
        SetTrack(p, DrumTrackType.HighTom,   ".... .... .... x...  .... .... ..x. .x..");
        SetTrack(p, DrumTrackType.FmPerc,    "..g. .x.. .g.. ..x.  ..g. .x.. .r.. ..x.");
        return p;
    }

    private static DrumPattern CreateHardAcidIndustrial()
    {
        var p = new DrumPattern { Name = "Hard Acid / Industrial", Genre = "Hard Techno", Bpm = 142, SwingPercent = 6, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X... X... X... X.g.");
        SetTrack(p, DrumTrackType.Snare,     ".... X... .... X..g");
        SetTrack(p, DrumTrackType.Clap,      ".... x... .... x.r.");
        SetTrack(p, DrumTrackType.ClosedHat, "x.gx x.gx x.gx x.xr");
        SetTrack(p, DrumTrackType.OpenHat,   "..X. ..X. ..X. ..X.");
        SetTrack(p, DrumTrackType.LowTom,    ".x.g ..x. .x.g ..x.");
        SetTrack(p, DrumTrackType.Cowbell,   "...X .... ..X. ....", 90);
        SetTrack(p, DrumTrackType.FmPerc,    "..g. x..g ..g. x.r.", 85);
        return p;
    }

    private static DrumPattern CreateMinimalHypnotic()
    {
        var p = new DrumPattern { Name = "Minimal Hypnotic", Genre = "Minimal", Bpm = 128, SwingPercent = 20, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X... X... X... X...");
        SetTrack(p, DrumTrackType.Clap,      ".... x... .... x..g");
        SetTrack(p, DrumTrackType.ClosedHat, "g.x. g.x. g.x. g.xr");
        SetTrack(p, DrumTrackType.OpenHat,   ".... ..g. .... ..x.", 75);
        SetTrack(p, DrumTrackType.LowTom,    "..g. .... .g.. ..g.");
        SetTrack(p, DrumTrackType.Rim,       ".g.. .x.. ..g. .x..");
        SetTrack(p, DrumTrackType.HighTom,   "...g .... ..x. ....", 85);
        SetTrack(p, DrumTrackType.FmPerc,    ".... ..g. .x.. ..g.", 80);
        return p;
    }

    private static DrumPattern CreateBreakbeatJungle()
    {
        var p = new DrumPattern { Name = "Breakbeat / Jungle", Genre = "DnB / Jungle", Bpm = 162, SwingPercent = 0, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X... .... ..X. ....");
        SetTrack(p, DrumTrackType.Snare,     ".... X..g .g.. X..g");
        SetTrack(p, DrumTrackType.ClosedHat, "x.gx x.gx x.gx x.gr");
        SetTrack(p, DrumTrackType.OpenHat,   ".... ..x. .... ..x.");
        SetTrack(p, DrumTrackType.Rim,       ".... ...g .... ...g");
        SetTrack(p, DrumTrackType.FmPerc,    "..g. .... ...x ..r.", 85);
        return p;
    }

    private static DrumPattern CreateHouseGroove()
    {
        var p = new DrumPattern { Name = "House Groove (Swing)", Genre = "House", Bpm = 125, SwingPercent = 34, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X... X... X... X...");
        SetTrack(p, DrumTrackType.Clap,      ".... X... .... X..g");
        SetTrack(p, DrumTrackType.ClosedHat, "g.xg g.xg g.xg g.xr");
        SetTrack(p, DrumTrackType.OpenHat,   "..X. ..X. ..X. ..X.");
        SetTrack(p, DrumTrackType.LowTom,    "...x .... ..x. ....");
        SetTrack(p, DrumTrackType.HighTom,   ".... ..x. .... .x..");
        SetTrack(p, DrumTrackType.Rim,       ".g.. ...g ..g. ....");
        return p;
    }

    private static DrumPattern CreateUkGarage2Step()
    {
        var p = new DrumPattern { Name = "UK Garage / 2-Step", Genre = "UKG", Bpm = 134, SwingPercent = 44, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X... .... ..X. ....");
        SetTrack(p, DrumTrackType.Snare,     ".... X... .... X..g");
        SetTrack(p, DrumTrackType.Clap,      ".... x... .... x...");
        SetTrack(p, DrumTrackType.ClosedHat, "..x. g.x. ..x. g.xr");
        SetTrack(p, DrumTrackType.OpenHat,   ".... ..x. .... ..x.");
        SetTrack(p, DrumTrackType.Rim,       "...x .... .x.. ..g.");
        SetTrack(p, DrumTrackType.FmPerc,    ".g.. .... x... g...", 85);
        return p;
    }

    private static DrumPattern CreateTrapHalftime()
    {
        var p = new DrumPattern { Name = "Trap / Halftime", Genre = "Trap", Bpm = 140, SwingPercent = 0, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X... ..X. ..X. ...g");
        SetTrack(p, DrumTrackType.Snare,     ".... .... X... ....");
        SetTrack(p, DrumTrackType.Clap,      ".... .... X... ....");
        SetTrack(p, DrumTrackType.ClosedHat, "x.x. r.x. x.x. R.x.");
        SetTrack(p, DrumTrackType.OpenHat,   ".... x... .... x...");
        SetTrack(p, DrumTrackType.Rim,       "...g .... .... .g..");
        SetTrack(p, DrumTrackType.FmPerc,    ".... ..g. .... ..x.");
        return p;
    }

    private static DrumPattern CreateIdmGlitchFm()
    {
        var p = new DrumPattern { Name = "IDM / Glitch FM", Genre = "IDM", Bpm = 138, SwingPercent = 12, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X..g ..X. ...x ..g.", 90);
        SetTrack(p, DrumTrackType.Snare,     ".... X..r .... x.g.", 85);
        SetTrack(p, DrumTrackType.ClosedHat, "x.r. x.g. R.x. g.r.", 80);
        SetTrack(p, DrumTrackType.OpenHat,   ".... .x.. .... .g..", 65);
        SetTrack(p, DrumTrackType.Rim,       ".x.. .g.. .r.. ..x.", 75);
        SetTrack(p, DrumTrackType.Cowbell,   "..g. .... x... g...", 70);
        SetTrack(p, DrumTrackType.FmPerc,    "g..x ..r. ..g. .R..", 85);
        return p;
    }

    private static DrumPattern CreateEmptyInit()
    {
        return new DrumPattern { Name = "Empty (Init)", Genre = "Blank", Bpm = 132, SwingPercent = 0, StepCount = 16 };
    }
}
