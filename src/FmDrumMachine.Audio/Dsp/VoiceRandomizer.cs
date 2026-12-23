using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Audio.Dsp;

public static class VoiceRandomizer
{
    public static void RandomizeVoice(DrumVoiceParams p, Random? rng = null)
    {
        rng ??= Random.Shared;

        double NextRange(double min, double max) => min + rng.NextDouble() * (max - min);

        switch (p.TrackType)
        {
            case DrumTrackType.Kick:
                p.PitchHz = NextRange(38, 68);
                p.DecayMs = NextRange(180, 480);
                p.PitchEnvAmount = NextRange(20, 44);
                p.PitchEnvDecayMs = NextRange(22, 65);
                p.FmRatio = NextRange(0.5, 2.5);
                p.FmDepth = NextRange(0.5, 5.0);
                p.FmDecayMs = NextRange(14, 65);
                p.NoiseMix = NextRange(0.0, 0.08);
                p.FilterCutoff = NextRange(0.50, 0.88);
                p.Drive = NextRange(0.15, 0.78);
                break;

            case DrumTrackType.Snare:
                p.PitchHz = NextRange(140, 260);
                p.DecayMs = NextRange(110, 280);
                p.PitchEnvAmount = NextRange(8, 24);
                p.PitchEnvDecayMs = NextRange(12, 35);
                p.FmRatio = NextRange(1.5, 4.8);
                p.FmDepth = NextRange(2.0, 8.5);
                p.FmDecayMs = NextRange(35, 130);
                p.NoiseMix = NextRange(0.35, 0.75);
                p.FilterCutoff = NextRange(0.55, 0.85);
                p.Drive = NextRange(0.10, 0.60);
                break;

            case DrumTrackType.Clap:
                p.PitchHz = NextRange(280, 560);
                p.DecayMs = NextRange(130, 310);
                p.PitchEnvAmount = NextRange(2, 14);
                p.PitchEnvDecayMs = NextRange(10, 28);
                p.FmRatio = NextRange(2.1, 5.5);
                p.FmDepth = NextRange(2.5, 8.0);
                p.FmDecayMs = NextRange(30, 110);
                p.NoiseMix = NextRange(0.60, 0.88);
                p.FilterCutoff = NextRange(0.48, 0.78);
                p.Drive = NextRange(0.10, 0.55);
                break;

            case DrumTrackType.ClosedHat:
                p.PitchHz = NextRange(380, 860);
                p.DecayMs = NextRange(24, 85);
                p.PitchEnvAmount = NextRange(0, 5);
                p.PitchEnvDecayMs = NextRange(5, 15);
                p.FmRatio = NextRange(2.1, 5.2);
                p.FmDepth = NextRange(5.0, 11.5);
                p.FmDecayMs = NextRange(20, 75);
                p.NoiseMix = NextRange(0.18, 0.52);
                p.FilterCutoff = NextRange(0.72, 0.94);
                p.Drive = NextRange(0.05, 0.45);
                break;

            case DrumTrackType.OpenHat:
                p.PitchHz = NextRange(380, 860);
                p.DecayMs = NextRange(180, 460);
                p.PitchEnvAmount = NextRange(0, 5);
                p.PitchEnvDecayMs = NextRange(6, 18);
                p.FmRatio = NextRange(2.1, 5.2);
                p.FmDepth = NextRange(5.5, 11.8);
                p.FmDecayMs = NextRange(140, 360);
                p.NoiseMix = NextRange(0.22, 0.55);
                p.FilterCutoff = NextRange(0.70, 0.92);
                p.Drive = NextRange(0.05, 0.45);
                break;

            case DrumTrackType.LowTom:
            case DrumTrackType.HighTom:
                bool isLow = p.TrackType == DrumTrackType.LowTom;
                p.PitchHz = isLow ? NextRange(68, 125) : NextRange(135, 250);
                p.DecayMs = NextRange(150, 340);
                p.PitchEnvAmount = NextRange(10, 30);
                p.PitchEnvDecayMs = NextRange(30, 80);
                p.FmRatio = NextRange(0.75, 2.5);
                p.FmDepth = NextRange(1.0, 6.5);
                p.FmDecayMs = NextRange(45, 150);
                p.NoiseMix = NextRange(0.0, 0.08);
                p.FilterCutoff = NextRange(0.60, 0.88);
                p.Drive = NextRange(0.10, 0.55);
                break;

            case DrumTrackType.Rim:
                p.PitchHz = NextRange(350, 780);
                p.DecayMs = NextRange(22, 85);
                p.PitchEnvAmount = NextRange(6, 20);
                p.PitchEnvDecayMs = NextRange(5, 18);
                p.FmRatio = NextRange(1.5, 4.5);
                p.FmDepth = NextRange(3.0, 9.5);
                p.FmDecayMs = NextRange(12, 60);
                p.NoiseMix = NextRange(0.04, 0.22);
                p.FilterCutoff = NextRange(0.65, 0.90);
                p.Drive = NextRange(0.12, 0.60);
                break;

            case DrumTrackType.Cowbell:
                p.PitchHz = NextRange(420, 740);
                p.DecayMs = NextRange(130, 380);
                p.PitchEnvAmount = NextRange(0, 4);
                p.PitchEnvDecayMs = NextRange(6, 18);
                p.FmRatio = NextRange(1.35, 2.45);
                p.FmDepth = NextRange(3.2, 9.5);
                p.FmDecayMs = NextRange(90, 280);
                p.NoiseMix = NextRange(0.0, 0.06);
                p.FilterCutoff = NextRange(0.65, 0.88);
                p.Drive = NextRange(0.10, 0.55);
                break;

            case DrumTrackType.FmPerc:
            default:
                p.PitchHz = NextRange(180, 820);
                p.DecayMs = NextRange(75, 320);
                p.PitchEnvAmount = NextRange(12, 46);
                p.PitchEnvDecayMs = NextRange(20, 110);
                p.FmRatio = NextRange(0.5, 6.5);
                p.FmDepth = NextRange(3.0, 11.5);
                p.FmDecayMs = NextRange(40, 220);
                p.NoiseMix = NextRange(0.0, 0.14);
                p.FilterCutoff = NextRange(0.65, 0.95);
                p.Drive = NextRange(0.12, 0.68);
                break;
        }
    }
}
