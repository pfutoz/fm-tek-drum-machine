using System.Runtime.Versioning;
using FmDrumMachine.Audio.Dsp;
using FmDrumMachine.Audio.Sequencer;
using FmDrumMachine.Core.Models;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace FmDrumMachine.Audio;

[SupportedOSPlatform("windows")]
public sealed class DrumAudioEngine : IDisposable
{
    private IWavePlayer? _outputDevice;
    private bool _disposed;

    public SequencerAudioProvider Sequencer { get; }
    public string OutputDriverName { get; private set; } = "Uninitialized";

    public DrumAudioEngine(DrumKit kit, DrumPattern pattern)
    {
        Sequencer = new SequencerAudioProvider(kit, pattern);
        InitializeOutput();
    }

    private void InitializeOutput()
    {
#pragma warning disable CS0618
        try
        {
            var wasapi = new WasapiOut(AudioClientShareMode.Shared, useEventSync: true, latency: 30);
            wasapi.Init(Sequencer);
            wasapi.Play();
            _outputDevice = wasapi;
            OutputDriverName = "WASAPI Shared (30ms)";
            return;
        }
        catch
        {
            // Fallback to WaveOut if WASAPI is unavailable
        }
#pragma warning restore CS0618

        try
        {
            var waveOut = new WaveOut();
            waveOut.Init(Sequencer);
            waveOut.Play();
            _outputDevice = waveOut;
            OutputDriverName = "WaveOut";
        }
        catch (Exception ex)
        {
            OutputDriverName = $"Audio Error: {ex.Message}";
        }
    }

    public SampleBuffer LoadSampleForTrack(int trackIndex, string filePath)
    {
        var buffer = SampleBuffer.LoadFromFile(filePath);
        Sequencer.SetVoiceSample(trackIndex, buffer);
        return buffer;
    }

    public void ClearSampleForTrack(int trackIndex)
    {
        Sequencer.SetVoiceSample(trackIndex, null);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Sequencer.Stop();
        _outputDevice?.Stop();
        _outputDevice?.Dispose();
    }
}
