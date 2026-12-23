using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace FmDrumMachine.Audio.Dsp;

public sealed class SampleBuffer
{
    public const int TargetSampleRate = 44100;

    public string FilePath { get; }
    public string FileName { get; }
    public float[] Samples { get; }

    public SampleBuffer(string filePath, float[] samples)
    {
        FilePath = filePath;
        FileName = Path.GetFileName(filePath);
        Samples = samples;
    }

    public static SampleBuffer LoadFromFile(string filePath)
    {
        using var reader = new AudioFileReader(filePath);
        ISampleProvider provider = reader;

        if (provider.WaveFormat.Channels > 1)
        {
            provider = new StereoToMonoSampleProvider(provider);
        }

        if (provider.WaveFormat.SampleRate != TargetSampleRate)
        {
            provider = new WdlResamplingSampleProvider(provider, TargetSampleRate);
        }

        var list = new List<float>(TargetSampleRate * 2);
        var temp = new float[4096];
        int read;
        int maxSamples = TargetSampleRate * 10; // Cap single drum sample at 10 seconds
        while ((read = provider.Read(temp.AsSpan())) > 0 && list.Count < maxSamples)
        {
            int toTake = Math.Min(read, maxSamples - list.Count);
            for (int i = 0; i < toTake; i++)
            {
                list.Add(temp[i]);
            }
        }

        // Peak-normalize gently if clipping
        float peak = 0f;
        for (int i = 0; i < list.Count; i++)
        {
            float abs = MathF.Abs(list[i]);
            if (abs > peak) peak = abs;
        }
        if (peak > 1.0f)
        {
            float scale = 0.98f / peak;
            for (int i = 0; i < list.Count; i++)
            {
                list[i] *= scale;
            }
        }

        return new SampleBuffer(filePath, list.ToArray());
    }
}
