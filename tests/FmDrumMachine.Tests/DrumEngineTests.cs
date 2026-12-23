using FmDrumMachine.Audio.Dsp;
using FmDrumMachine.Audio.Export;
using FmDrumMachine.Audio.Sequencer;
using FmDrumMachine.Core.Models;
using FmDrumMachine.Core.Presets;
using FmDrumMachine.Core.Storage;
using NAudio.Wave;

namespace FmDrumMachine.Tests;

public class DrumEngineTests
{
    [Fact]
    public void AllBuiltInKits_ProduceFiniteNonSilentAudio_ForAllVoices()
    {
        Assert.True(BuiltInKits.All.Count >= 5);

        foreach (var kit in BuiltInKits.All)
        {
            Assert.Equal(DrumTrackInfo.TrackCount, kit.Voices.Length);

            foreach (var voiceParams in kit.Voices)
            {
                var voice = new FmDrumVoice();
                voice.Trigger(0.9, voiceParams);

                double peak = 0.0;
                for (int i = 0; i < 4410; i++)
                {
                    double s = voice.NextSample(voiceParams);
                    Assert.False(double.IsNaN(s), $"NaN in {kit.Name} / {voiceParams.TrackType}");
                    Assert.False(double.IsInfinity(s), $"Infinity in {kit.Name} / {voiceParams.TrackType}");
                    peak = Math.Max(peak, Math.Abs(s));
                }

                Assert.True(peak > 0.05, $"Expected audible signal for {kit.Name} / {voiceParams.TrackType}, got peak {peak}");
            }
        }
    }

    [Fact]
    public void SequencerClock_ComputesExactStepDuration_AndSwingPairInvariance()
    {
        // At 120 BPM, 1 beat = 0.5s = 22050 samples; 16th note = 5512.5 samples
        double straight = SequencerAudioProvider.ComputeStepDurationSamples(120.0, 0.0, 0);
        Assert.Equal(5512.5, straight, precision: 5);

        // With swing, even step is longer and odd step is shorter, but their sum equals 2 * straight
        double evenSwing = SequencerAudioProvider.ComputeStepDurationSamples(120.0, 40.0, 0);
        double oddSwing = SequencerAudioProvider.ComputeStepDurationSamples(120.0, 40.0, 1);
        Assert.True(evenSwing > straight);
        Assert.True(oddSwing < straight);
        Assert.Equal(straight * 2.0, evenSwing + oddSwing, precision: 5);
    }

    [Fact]
    public void ClosedHat_ChokesOpenHatRapidly()
    {
        var kit = BuiltInKits.CreateFmTechno();
        var ohParams = kit.Voices[(int)DrumTrackType.OpenHat];
        var ohVoice = new FmDrumVoice();
        ohVoice.Trigger(1.0, ohParams);

        // Warm up 500 samples
        for (int i = 0; i < 500; i++) ohVoice.NextSample(ohParams);

        // Trigger choke and advance ~20ms (882 samples)
        ohVoice.TriggerChoke();
        for (int i = 0; i < 882; i++) ohVoice.NextSample(ohParams);

        double tailPeak = 0.0;
        for (int i = 0; i < 441; i++)
        {
            tailPeak = Math.Max(tailPeak, Math.Abs(ohVoice.NextSample(ohParams)));
        }
        Assert.True(tailPeak < 0.02, $"Expected choked OH to decay below 0.02, got {tailPeak}");
    }

    [Fact]
    public void PresetStorage_RoundTripsKitAndPattern()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"fmdrum-test-{Guid.NewGuid():N}.json");
        try
        {
            var original = new ProjectPreset
            {
                Kit = BuiltInKits.CreateMegaDriveFm(),
                Pattern = BuiltInPatterns.All[3].Clone()
            };
            original.Pattern.Tracks[0][0].SubSteps = 3;
            original.Pattern.Tracks[0][0].Probability = 75;

            PresetStorage.SaveProject(tempFile, original);
            var loaded = PresetStorage.LoadProject(tempFile);

            Assert.Equal(original.Kit.Name, loaded.Kit.Name);
            Assert.Equal(original.Pattern.Name, loaded.Pattern.Name);
            Assert.Equal(original.Pattern.Bpm, loaded.Pattern.Bpm);
            Assert.Equal(3, loaded.Pattern.Tracks[0][0].SubSteps);
            Assert.Equal(75, loaded.Pattern.Tracks[0][0].Probability);
            Assert.Equal(original.Kit.Voices[0].FmDepth, loaded.Kit.Voices[0].FmDepth, precision: 5);
        }
        finally
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }
    }

    [Fact]
    public void WavExporter_ExportsValidLoopAndOneShotWav()
    {
        string loopPath = Path.Combine(Path.GetTempPath(), $"fmdrum-loop-{Guid.NewGuid():N}.wav");
        string hitPath = Path.Combine(Path.GetTempPath(), $"fmdrum-hit-{Guid.NewGuid():N}.wav");

        try
        {
            var kit = BuiltInKits.CreateFmTechno();
            var pattern = BuiltInPatterns.All[0].Clone();
            var emptySamples = new SampleBuffer?[DrumTrackInfo.TrackCount];

            WavExporter.ExportPatternLoop(loopPath, kit, pattern, emptySamples, repeatCount: 1);
            WavExporter.ExportVoiceOneShot(hitPath, kit.Voices[0], null);

            Assert.True(File.Exists(loopPath));
            Assert.True(new FileInfo(loopPath).Length > 10000);

            using (var reader = new WaveFileReader(loopPath))
            {
                Assert.Equal(44100, reader.WaveFormat.SampleRate);
                Assert.Equal(2, reader.WaveFormat.Channels);
                Assert.True(reader.TotalTime.TotalSeconds > 1.5);
            }

            using (var reader = new WaveFileReader(hitPath))
            {
                Assert.Equal(44100, reader.WaveFormat.SampleRate);
                Assert.Equal(1, reader.WaveFormat.Channels);
                Assert.True(reader.TotalTime.TotalSeconds >= 0.25);
            }
        }
        finally
        {
            if (File.Exists(loopPath)) File.Delete(loopPath);
            if (File.Exists(hitPath)) File.Delete(hitPath);
        }
    }

    [Fact]
    public void VoiceRandomizer_ProducesValidAudibleVoices()
    {
        var rng = new Random(12345);
        var kit = BuiltInKits.CreateFmTechno();

        foreach (var vp in kit.Voices)
        {
            VoiceRandomizer.RandomizeVoice(vp, rng);
            var wave = FmDrumVoice.RenderPreviewWaveform(vp, null, 2205);
            float peak = wave.Max(MathF.Abs);
            Assert.True(peak > 0.05f, $"Randomized {vp.TrackType} produced silent output");
            Assert.All(wave, s => Assert.False(float.IsNaN(s)));
        }
    }

    [Fact]
    public void AllBuiltInVoicePresets_ProduceValidAudibleAudio()
    {
        int totalCount = 0;
        for (int t = 0; t < DrumTrackInfo.TrackCount; t++)
        {
            var presets = BuiltInVoicePresets.GetForTrack((DrumTrackType)t);
            Assert.True(presets.Count >= 6, $"Expected at least 6 presets for {(DrumTrackType)t}");

            foreach (var item in presets)
            {
                totalCount++;
                var wave = FmDrumVoice.RenderPreviewWaveform(item.Params, null, 4410);
                float peak = wave.Max(MathF.Abs);
                Assert.True(peak > 0.05f, $"Preset '{item.Name}' produced silent output (peak={peak})");
                Assert.All(wave, s => Assert.False(float.IsNaN(s)));
            }
        }
        Assert.True(totalCount >= 60);
    }
}
