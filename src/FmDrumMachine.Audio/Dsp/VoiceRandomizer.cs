using FmDrumMachine.Core.Dx7;
using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Audio.Dsp;

public static class VoiceRandomizer
{
    public static void RandomizeVoice(DrumVoiceParams vp, Random? rng = null)
    {
        rng ??= Random.Shared;
        var p = vp.Dx7;

        p.Algorithm = rng.Next(0, 32);
        p.Feedback = rng.Next(2, 8);
        p.OscKeySync = 1;

        var algo = Dx7Algorithms.Get(p.Algorithm);
        bool isMetallic = vp.TrackType is DrumTrackType.ClosedHat or DrumTrackType.OpenHat or DrumTrackType.Clap;
        bool isKick = vp.TrackType == DrumTrackType.Kick;

        p.PitchEgRate1 = 99;
        p.PitchEgRate2 = rng.Next(62, 88);
        p.PitchEgRate3 = 70;
        p.PitchEgRate4 = 99;
        p.PitchEgLevel1 = isKick ? rng.Next(70, 92) : isMetallic ? 50 : rng.Next(50, 86);
        p.PitchEgLevel2 = 50;
        p.PitchEgLevel3 = 50;
        p.PitchEgLevel4 = 50;

        for (int i = 0; i < 6; i++)
        {
            var op = p.Operators[i];
            op.Enabled = true;
            op.OscMode = isMetallic ? 1 : 0;
            op.FreqCoarse = isMetallic ? rng.Next(2, 4) : (algo.IsCarrier[i] ? rng.Next(1, 3) : rng.Next(1, 10));
            op.FreqFine = isMetallic ? rng.Next(0, 99) : (algo.IsCarrier[i] ? 0 : rng.Next(0, 99));
            op.Detune = rng.Next(4, 11);
            op.OutputLevel = algo.IsCarrier[i] ? rng.Next(88, 99) : rng.Next(55, 96);

            int decay = vp.TrackType switch
            {
                DrumTrackType.ClosedHat or DrumTrackType.Rim => rng.Next(72, 88),
                DrumTrackType.OpenHat => rng.Next(38, 56),
                DrumTrackType.Kick => rng.Next(40, 56),
                _ => rng.Next(48, 72)
            };

            op.EgRate1 = 99;
            op.EgLevel1 = 99;
            op.EgRate2 = algo.IsCarrier[i] ? decay : Math.Min(99, decay + rng.Next(4, 18));
            op.EgLevel2 = 0;
            op.EgRate3 = decay;
            op.EgLevel3 = 0;
            op.EgRate4 = Math.Min(99, decay + 12);
            op.EgLevel4 = 0;
        }

        p.Name = $"RND {DrumTrackInfo.GetShortName(vp.TrackType)} {rng.Next(10, 99)}";
    }
}
