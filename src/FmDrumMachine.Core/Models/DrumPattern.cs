namespace FmDrumMachine.Core.Models;

public sealed class StepCell
{
    /// <summary>0 = Off, 1 = Ghost (45%), 2 = Normal (80%), 3 = Accent (100%)</summary>
    public int Velocity { get; set; }

    /// <summary>1 = single hit, 2..4 = sub-step roll / flam</summary>
    public int SubSteps { get; set; } = 1;

    /// <summary>Trigger probability in percent (10..100)</summary>
    public int Probability { get; set; } = 100;

    public double VelocityGain => Velocity switch
    {
        1 => 0.45,
        2 => 0.80,
        3 => 1.00,
        _ => 0.0
    };

    public StepCell Clone() => new()
    {
        Velocity = Velocity,
        SubSteps = SubSteps,
        Probability = Probability
    };
}

public sealed class DrumPattern
{
    public const int MaxSteps = 32;

    public string Name { get; set; } = "Untitled Pattern";
    public string Genre { get; set; } = "Electronic";
    public double Bpm { get; set; } = 128.0;
    public double SwingPercent { get; set; } = 0.0;
    public int StepCount { get; set; } = 16;

    /// <summary>10 tracks x 32 steps</summary>
    public StepCell[][] Tracks { get; set; } = CreateEmptyTracks();

    public static StepCell[][] CreateEmptyTracks()
    {
        var tracks = new StepCell[DrumTrackInfo.TrackCount][];
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            tracks[t] = new StepCell[MaxSteps];
            for (int s = 0; s < MaxSteps; s++)
            {
                tracks[t][s] = new StepCell();
            }
        }
        return tracks;
    }

    public DrumPattern Clone()
    {
        var copy = new DrumPattern
        {
            Name = Name,
            Genre = Genre,
            Bpm = Bpm,
            SwingPercent = SwingPercent,
            StepCount = StepCount,
            Tracks = new StepCell[Tracks.Length][]
        };
        for (int t = 0; t < Tracks.Length; t++)
        {
            copy.Tracks[t] = new StepCell[Tracks[t].Length];
            for (int s = 0; s < Tracks[t].Length; s++)
            {
                copy.Tracks[t][s] = Tracks[t][s].Clone();
            }
        }
        return copy;
    }
}
