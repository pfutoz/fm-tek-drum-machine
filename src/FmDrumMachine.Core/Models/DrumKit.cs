namespace FmDrumMachine.Core.Models;

public sealed class DrumKit
{
    public string Name { get; set; } = "Default FM Kit";
    public string Description { get; set; } = string.Empty;
    public DrumVoiceParams[] Voices { get; set; } = new DrumVoiceParams[DrumTrackInfo.TrackCount];

    public DrumKit Clone()
    {
        var copy = new DrumKit
        {
            Name = Name,
            Description = Description,
            Voices = new DrumVoiceParams[Voices.Length]
        };
        for (int i = 0; i < Voices.Length; i++)
        {
            copy.Voices[i] = Voices[i].Clone();
        }
        return copy;
    }
}
