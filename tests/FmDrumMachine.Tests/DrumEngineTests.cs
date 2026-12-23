using FmDrumMachine.Audio.Dsp;
using FmDrumMachine.Audio.Dx7;
using FmDrumMachine.Audio.Export;
using FmDrumMachine.Audio.Midi;
using FmDrumMachine.Audio.Sequencer;
using FmDrumMachine.Core.Dx7;
using FmDrumMachine.Core.Models;
using FmDrumMachine.Core.Presets;
using FmDrumMachine.Core.Storage;
using NAudio.Midi;
using NAudio.Wave;

namespace FmDrumMachine.Tests;

public class DrumEngineTests
{
    [Fact]
    public void Dx7Sysex_Vmem4104AndVced163_RoundTripAccurately()
    {
        var original = BuiltInDx7Cartridge.Create();
        Assert.Equal(32, original.Patches.Count);

        byte[] vmemBytes = Dx7SysexParser.ExportVmemBank(original.Patches);
        Assert.Equal(Dx7SysexParser.VmemTotalSize, vmemBytes.Length); // 4104 bytes
        Assert.Equal(0xF0, vmemBytes[0]);
        Assert.Equal(0x43, vmemBytes[1]);
        Assert.Equal(0x09, vmemBytes[3]);
        Assert.Equal(0xF7, vmemBytes[^1]);

        var parsedBank = Dx7SysexParser.ParseBytes(vmemBytes, "RoundTrip");
        Assert.Equal(32, parsedBank.Patches.Count);

        for (int i = 0; i < 32; i++)
        {
            var a = original.Patches[i];
            var b = parsedBank.Patches[i];
            Assert.Equal(a.Name.Trim(), b.Name.Trim());
            Assert.Equal(a.Algorithm, b.Algorithm);
            Assert.Equal(a.Feedback, b.Feedback);
            Assert.Equal(a.PitchEgLevel1, b.PitchEgLevel1);
            for (int op = 0; op < 6; op++)
            {
                Assert.Equal(a.Operators[op].OutputLevel, b.Operators[op].OutputLevel);
                Assert.Equal(a.Operators[op].OscMode, b.Operators[op].OscMode);
                Assert.Equal(a.Operators[op].FreqCoarse, b.Operators[op].FreqCoarse);
                Assert.Equal(a.Operators[op].FreqFine, b.Operators[op].FreqFine);
                Assert.Equal(a.Operators[op].EgRate2, b.Operators[op].EgRate2);
            }
        }

        // Single VCED 163-byte round-trip
        byte[] vcedBytes = Dx7SysexParser.ExportVcedSingle(original.Patches[0]);
        Assert.Equal(Dx7SysexParser.VcedTotalSize, vcedBytes.Length); // 163 bytes
        var parsedSingle = Dx7SysexParser.ParseBytes(vcedBytes, "Single");
        Assert.Single(parsedSingle.Patches);
        Assert.Equal(original.Patches[0].Name.Trim(), parsedSingle.Patches[0].Name.Trim());
    }

    [Fact]
    public void Dx7Engine_All32Algorithms_ProduceFiniteAudibleAudio()
    {
        for (int algo = 0; algo < 32; algo++)
        {
            var patch = new Dx7Patch { Name = $"ALGO {algo + 1}", Algorithm = algo, Feedback = 5 };
            for (int op = 0; op < 6; op++)
            {
                patch.Operators[op].OutputLevel = 92;
                patch.Operators[op].FreqCoarse = op + 1;
                patch.Operators[op].EgRate1 = 99;
                patch.Operators[op].EgRate2 = 55;
                patch.Operators[op].EgLevel2 = 0;
            }

            var vp = new DrumVoiceParams { Dx7 = patch, TriggerMidiNote = 48, GateMs = 150, Level = 0.9 };
            var wave = Dx7Voice.RenderPreviewWaveform(vp, null, 2205);
            float peak = wave.Max(MathF.Abs);
            Assert.True(peak > 0.05f, $"Algorithm {algo + 1} produced silent output");
            Assert.All(wave, s => Assert.False(float.IsNaN(s) || float.IsInfinity(s)));
        }
    }

    [Fact]
    public void Dx7OperatorFrequency_FixedAndRatioModesWorkCorrectly()
    {
        var fixedOp = new Dx7OperatorParams { OscMode = 1, FreqCoarse = 3, FreqFine = 0, Detune = 7 }; // 10^3 = 1000 Hz
        double fLow = Dx7Voice.ComputeOperatorFrequency(fixedOp, 110.0);
        double fHigh = Dx7Voice.ComputeOperatorFrequency(fixedOp, 880.0);
        Assert.Equal(1000.0, fLow, precision: 2);
        Assert.Equal(1000.0, fHigh, precision: 2);

        var ratioOp = new Dx7OperatorParams { OscMode = 0, FreqCoarse = 2, FreqFine = 0, Detune = 7 };
        Assert.Equal(440.0, Dx7Voice.ComputeOperatorFrequency(ratioOp, 220.0), precision: 2);
        Assert.Equal(880.0, Dx7Voice.ComputeOperatorFrequency(ratioOp, 440.0), precision: 2);
    }

    [Fact]
    public void BuiltInDx7Cartridge_AndAllKits_ProduceFiniteAudibleAudio()
    {
        var cart = BuiltInDx7Cartridge.Create();
        Assert.Equal(32, cart.Patches.Count);

        foreach (var patch in cart.Patches)
        {
            var vp = new DrumVoiceParams { Dx7 = patch, TriggerMidiNote = 48, GateMs = 160, Level = 0.9 };
            var wave = Dx7Voice.RenderPreviewWaveform(vp, null, 4410);
            float peak = wave.Max(MathF.Abs);
            Assert.True(peak > 0.05f, $"Built-in DX7 patch '{patch.Name}' produced silent output (peak={peak})");
            Assert.All(wave, s => Assert.False(float.IsNaN(s)));
        }

        foreach (var kit in BuiltInKits.All)
        {
            Assert.Equal(DrumTrackInfo.TrackCount, kit.Voices.Length);
            foreach (var vp in kit.Voices)
            {
                var wave = Dx7Voice.RenderPreviewWaveform(vp, null, 4410);
                Assert.True(wave.Max(MathF.Abs) > 0.05f, $"Kit '{kit.Name}' / {vp.TrackType} silent");
            }
        }
    }

    [Fact]
    public void MidiDrumImporter_ImportsTempoAndGmDrumSteps()
    {
        string tempMidi = Path.Combine(Path.GetTempPath(), $"fmtek-test-{Guid.NewGuid():N}.mid");
        try
        {
            const int tpq = 480;
            var collection = new MidiEventCollection(1, tpq);
            collection.AddEvent(new TempoEvent(500_000, 0), 0); // 120 BPM
            // Channel 10: Kick on step 0 (tick 0), Snare on step 4 (tick 480), CH on step 2 (tick 240)
            collection.AddEvent(new NoteOnEvent(0, 10, 36, 120, 60), 0);
            collection.AddEvent(new NoteOnEvent(240, 10, 42, 80, 60), 0);
            collection.AddEvent(new NoteOnEvent(480, 10, 38, 110, 60), 0);
            collection.AddEvent(new MetaEvent(MetaEventType.EndTrack, 0, 960), 0);
            MidiFile.Export(tempMidi, collection);

            var pattern = MidiDrumImporter.LoadFromFile(tempMidi);
            Assert.Equal(120.0, pattern.Bpm);
            Assert.Equal(3, pattern.Tracks[(int)DrumTrackType.Kick][0].Velocity);
            Assert.Equal(2, pattern.Tracks[(int)DrumTrackType.ClosedHat][2].Velocity);
            Assert.Equal(3, pattern.Tracks[(int)DrumTrackType.Snare][4].Velocity);
        }
        finally
        {
            if (File.Exists(tempMidi)) File.Delete(tempMidi);
        }
    }

    [Fact]
    public void SequencerClock_Choke_JsonStorage_AndWavExport_Work()
    {
        // Clock & Swing
        double straight = SequencerAudioProvider.ComputeStepDurationSamples(120.0, 0.0, 0);
        Assert.Equal(5512.5, straight, precision: 5);
        double evenSwing = SequencerAudioProvider.ComputeStepDurationSamples(120.0, 40.0, 0);
        double oddSwing = SequencerAudioProvider.ComputeStepDurationSamples(120.0, 40.0, 1);
        Assert.Equal(straight * 2.0, evenSwing + oddSwing, precision: 5);

        // Choke
        var kit = BuiltInKits.CreateCyberTechnoDx7();
        var ohParams = kit.Voices[(int)DrumTrackType.OpenHat];
        var ohVoice = new Dx7Voice();
        ohVoice.Trigger(1.0, ohParams);
        for (int i = 0; i < 500; i++) ohVoice.NextSample(ohParams);
        ohVoice.TriggerChoke();
        for (int i = 0; i < 882; i++) ohVoice.NextSample(ohParams);
        double tailPeak = 0.0;
        for (int i = 0; i < 441; i++) tailPeak = Math.Max(tailPeak, Math.Abs(ohVoice.NextSample(ohParams)));
        Assert.True(tailPeak < 0.03, $"Expected choked OH < 0.03, got {tailPeak}");

        // JSON Round-trip + WAV Export
        string jsonPath = Path.Combine(Path.GetTempPath(), $"fmtek-dx7-{Guid.NewGuid():N}.json");
        string wavPath = Path.Combine(Path.GetTempPath(), $"fmtek-dx7-{Guid.NewGuid():N}.wav");
        try
        {
            var preset = new ProjectPreset { Kit = kit, Pattern = BuiltInPatterns.All[0].Clone() };
            PresetStorage.SaveProject(jsonPath, preset);
            var loaded = PresetStorage.LoadProject(jsonPath);
            Assert.Equal(kit.Voices[0].Dx7.Name, loaded.Kit.Voices[0].Dx7.Name);

            WavExporter.ExportPatternLoop(wavPath, kit, preset.Pattern, new SampleBuffer?[DrumTrackInfo.TrackCount], repeatCount: 1);
            using var reader = new WaveFileReader(wavPath);
            Assert.Equal(44100, reader.WaveFormat.SampleRate);
            Assert.Equal(2, reader.WaveFormat.Channels);
            Assert.True(reader.TotalTime.TotalSeconds > 2.5);
        }
        finally
        {
            if (File.Exists(jsonPath)) File.Delete(jsonPath);
            if (File.Exists(wavPath)) File.Delete(wavPath);
        }
    }
}
