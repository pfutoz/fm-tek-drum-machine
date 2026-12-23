using FmDrumMachine.Audio.Dsp;
using FmDrumMachine.Audio.Dx7;
using FmDrumMachine.Audio.Sequencer;
using FmDrumMachine.Core.Models;
using NAudio.Wave;

namespace FmDrumMachine.Audio.Export;

public static class WavExporter
{
    public static void ExportPatternLoop(
        string outputPath,
        DrumKit kit,
        DrumPattern pattern,
        IReadOnlyList<SampleBuffer?> samples,
        int repeatCount = 2,
        double masterVolume = 0.85)
    {
        var offlineSeq = new SequencerAudioProvider(kit.Clone(), pattern.Clone(), randomSeed: 42)
        {
            MasterVolume = masterVolume
        };

        for (int i = 0; i < samples.Count && i < DrumTrackInfo.TrackCount; i++)
        {
            offlineSeq.SetVoiceSample(i, samples[i]);
        }

        double totalFramesExact = 0.0;
        int steps = Math.Clamp(pattern.StepCount, 1, DrumPattern.MaxSteps);
        for (int rep = 0; rep < Math.Max(1, repeatCount); rep++)
        {
            for (int s = 0; s < steps; s++)
            {
                totalFramesExact += SequencerAudioProvider.ComputeStepDurationSamples(pattern.Bpm, pattern.SwingPercent, s);
            }
        }

        int totalFrames = (int)Math.Round(totalFramesExact);
        offlineSeq.Start();

        var outFormat = new WaveFormat(SequencerAudioProvider.SampleRate, 16, SequencerAudioProvider.Channels);
        using var writer = new WaveFileWriter(outputPath, outFormat);

        const int chunkFrames = 2048;
        var floatBuf = new float[chunkFrames * SequencerAudioProvider.Channels];
        int remaining = totalFrames;

        while (remaining > 0)
        {
            int framesToRead = Math.Min(chunkFrames, remaining);
            int samplesToRead = framesToRead * SequencerAudioProvider.Channels;
            offlineSeq.Read(floatBuf, 0, samplesToRead);
            writer.WriteSamples(floatBuf, 0, samplesToRead);
            remaining -= framesToRead;
        }
    }

    public static void ExportVoiceOneShot(
        string outputPath,
        DrumVoiceParams voiceParams,
        SampleBuffer? sampleBuffer)
    {
        var voice = new Dx7Voice();
        voice.SetSample(sampleBuffer);
        voice.Trigger(1.0, voiceParams);

        double durationSec = Math.Clamp((voiceParams.GateMs + 650.0) / 1000.0, 0.35, 3.0);
        int totalFrames = (int)(Dx7Voice.SampleRate * durationSec);

        var outFormat = new WaveFormat((int)Dx7Voice.SampleRate, 16, 1);
        using var writer = new WaveFileWriter(outputPath, outFormat);

        var chunk = new float[2048];
        int remaining = totalFrames;
        while (remaining > 0)
        {
            int n = Math.Min(chunk.Length, remaining);
            for (int i = 0; i < n; i++)
            {
                chunk[i] = (float)Math.Clamp(voice.NextSample(voiceParams), -1.0, 1.0);
            }
            writer.WriteSamples(chunk, 0, n);
            remaining -= n;
        }
    }
}
