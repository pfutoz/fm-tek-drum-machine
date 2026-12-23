using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Core.Presets;

public static class BuiltInPatterns
{
    public static IReadOnlyList<DrumPattern> All { get; } =
    [
        CreateFourOnTheFloorTechno(),
        CreateHardAcidIndustrial(),
        CreateMinimalHypnotic(),
        CreateElectroFunk(),
        CreateBreakbeatJungle(),
        CreateHouseGroove(),
        CreateUkGarage2Step(),
        CreateTrapHalftime(),
        CreateIdmGlitchFm(),
        CreateEmptyInit()
    ];

    /// <summary>
    /// Helper: parses a 16 or 32 char pattern string.
    /// '.' = Off, 'g' = Ghost(1), 'x' = Normal(2), 'X' = Accent(3), 'r' = Roll(2x), 'R' = Roll(3x)
    /// </summary>
    private static void SetTrack(DrumPattern p, DrumTrackType track, string notation, int probability = 100)
    {
        int t = (int)track;
        for (int i = 0; i < notation.Length && i < DrumPattern.MaxSteps; i++)
        {
            char c = notation[i];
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

    private static DrumPattern CreateFourOnTheFloorTechno()
    {
        var p = new DrumPattern { Name = "4-on-the-Floor Techno", Genre = "Techno", Bpm = 132, SwingPercent = 0, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X...X...X...X...");
        SetTrack(p, DrumTrackType.Snare,     "....x.......x...");
        SetTrack(p, DrumTrackType.Clap,      "....X.......X..g");
        SetTrack(p, DrumTrackType.ClosedHat, "x.g.x.g.x.g.x.gx");
        SetTrack(p, DrumTrackType.OpenHat,   "..X...X...X...X.");
        SetTrack(p, DrumTrackType.LowTom,    "..g........x..g.");
        SetTrack(p, DrumTrackType.Rim,       "...x..g...x.....");
        SetTrack(p, DrumTrackType.FmPerc,    ".g....x...g..x..", 85);
        return p;
    }

    private static DrumPattern CreateHardAcidIndustrial()
    {
        var p = new DrumPattern { Name = "Hard Acid / Industrial", Genre = "Hard Techno", Bpm = 140, SwingPercent = 0, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X...X...X...X.g.");
        SetTrack(p, DrumTrackType.Snare,     "....X.......X...");
        SetTrack(p, DrumTrackType.Clap,      "....x.......x.r.");
        SetTrack(p, DrumTrackType.ClosedHat, "x.x.x.x.x.x.x.xr");
        SetTrack(p, DrumTrackType.OpenHat,   "..X...X...X...X.");
        SetTrack(p, DrumTrackType.LowTom,    ".x....x..x....x.");
        SetTrack(p, DrumTrackType.Cowbell,   "...X......X.....", 90);
        SetTrack(p, DrumTrackType.FmPerc,    "..g.x...g...x.g.", 80);
        return p;
    }

    private static DrumPattern CreateMinimalHypnotic()
    {
        var p = new DrumPattern { Name = "Minimal Hypnotic", Genre = "Minimal", Bpm = 128, SwingPercent = 12, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X...X...X...X...");
        SetTrack(p, DrumTrackType.Clap,      "....x.......x...");
        SetTrack(p, DrumTrackType.ClosedHat, "..x...x...x...x.");
        SetTrack(p, DrumTrackType.OpenHat,   "..............g.", 70);
        SetTrack(p, DrumTrackType.Rim,       ".g...x....g..x..");
        SetTrack(p, DrumTrackType.HighTom,   "...g......x.....", 85);
        SetTrack(p, DrumTrackType.FmPerc,    "......g..x....g.", 80);
        return p;
    }

    private static DrumPattern CreateElectroFunk()
    {
        var p = new DrumPattern { Name = "Electro Funk", Genre = "Electro", Bpm = 118, SwingPercent = 8, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X.....X...X.....");
        SetTrack(p, DrumTrackType.Snare,     "....X.......X...");
        SetTrack(p, DrumTrackType.Clap,      "....x.......X..g");
        SetTrack(p, DrumTrackType.ClosedHat, "x.x.x.x.x.x.x.xr");
        SetTrack(p, DrumTrackType.OpenHat,   "..x...........x.");
        SetTrack(p, DrumTrackType.Cowbell,   "X..x..x...x..x..");
        SetTrack(p, DrumTrackType.LowTom,    ".............x..");
        SetTrack(p, DrumTrackType.HighTom,   "............x...");
        SetTrack(p, DrumTrackType.FmPerc,    "..g......x....g.");
        return p;
    }

    private static DrumPattern CreateBreakbeatJungle()
    {
        var p = new DrumPattern { Name = "Breakbeat / Jungle", Genre = "DnB / Jungle", Bpm = 160, SwingPercent = 0, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X.........X.....");
        SetTrack(p, DrumTrackType.Snare,     "....X..g.g..X..g");
        SetTrack(p, DrumTrackType.ClosedHat, "x.x.x.x.x.x.x.x.");
        SetTrack(p, DrumTrackType.OpenHat,   "......x.......x.");
        SetTrack(p, DrumTrackType.Rim,       ".......g.......g");
        SetTrack(p, DrumTrackType.FmPerc,    "..g........x....", 80);
        return p;
    }

    private static DrumPattern CreateHouseGroove()
    {
        var p = new DrumPattern { Name = "House Groove (Swing)", Genre = "House", Bpm = 124, SwingPercent = 32, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X...X...X...X...");
        SetTrack(p, DrumTrackType.Clap,      "....X.......X...");
        SetTrack(p, DrumTrackType.ClosedHat, "g.g.g.g.g.g.g.gx");
        SetTrack(p, DrumTrackType.OpenHat,   "..X...X...X...X.");
        SetTrack(p, DrumTrackType.LowTom,    "...x......x.....");
        SetTrack(p, DrumTrackType.HighTom,   "......x......x..");
        SetTrack(p, DrumTrackType.Rim,       ".g.....g..g.....");
        return p;
    }

    private static DrumPattern CreateUkGarage2Step()
    {
        var p = new DrumPattern { Name = "UK Garage / 2-Step", Genre = "UKG", Bpm = 134, SwingPercent = 42, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X.........X.....");
        SetTrack(p, DrumTrackType.Snare,     "....X.......X...");
        SetTrack(p, DrumTrackType.Clap,      "....x.......x...");
        SetTrack(p, DrumTrackType.ClosedHat, "..x.g.x...x.g.xr");
        SetTrack(p, DrumTrackType.OpenHat,   "......x.......x.");
        SetTrack(p, DrumTrackType.Rim,       "...x.....x....g.");
        SetTrack(p, DrumTrackType.FmPerc,    ".g......x...g...", 85);
        return p;
    }

    private static DrumPattern CreateTrapHalftime()
    {
        var p = new DrumPattern { Name = "Trap / Halftime", Genre = "Trap", Bpm = 140, SwingPercent = 0, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X.....X...X....g");
        SetTrack(p, DrumTrackType.Snare,     "........X.......");
        SetTrack(p, DrumTrackType.Clap,      "........X.......");
        SetTrack(p, DrumTrackType.ClosedHat, "x.x.r.x.x.x.R.x.");
        SetTrack(p, DrumTrackType.OpenHat,   "....x.......x...");
        SetTrack(p, DrumTrackType.Rim,       "...g.........g..");
        SetTrack(p, DrumTrackType.FmPerc,    "......g.......x.");
        return p;
    }

    private static DrumPattern CreateIdmGlitchFm()
    {
        var p = new DrumPattern { Name = "IDM / Glitch FM", Genre = "IDM", Bpm = 138, SwingPercent = 10, StepCount = 16 };
        SetTrack(p, DrumTrackType.Kick,      "X..g..X....x..g.", 90);
        SetTrack(p, DrumTrackType.Snare,     "....X..r....x.g.", 85);
        SetTrack(p, DrumTrackType.ClosedHat, "x.r.x.g.R.x.g.r.", 80);
        SetTrack(p, DrumTrackType.OpenHat,   ".....x.......g..", 65);
        SetTrack(p, DrumTrackType.Rim,       ".x...g...r....x.", 75);
        SetTrack(p, DrumTrackType.Cowbell,   "..g.....x...g...", 70);
        SetTrack(p, DrumTrackType.FmPerc,    "g..x..r...g..R..", 85);
        return p;
    }

    private static DrumPattern CreateEmptyInit()
    {
        return new DrumPattern { Name = "Empty (Init)", Genre = "Blank", Bpm = 128, SwingPercent = 0, StepCount = 16 };
    }
}
