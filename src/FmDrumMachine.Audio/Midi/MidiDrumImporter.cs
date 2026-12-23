using FmDrumMachine.Core.Models;
using NAudio.Midi;

namespace FmDrumMachine.Audio.Midi;

/// <summary>
/// Imports standard MIDI (.mid / .midi) drum patterns into FM-TEK's 10-track, 16/32-step sequencer.
/// Supports General MIDI (GM) drum note mapping, BPM tempo extraction, and velocity quantization.
/// </summary>
public static class MidiDrumImporter
{
    public static DrumPattern LoadFromFile(string filePath)
    {
        var midi = new MidiFile(filePath, false);
        return ConvertToPattern(midi, Path.GetFileNameWithoutExtension(filePath));
    }

    public static DrumPattern ConvertToPattern(MidiFile midi, string patternName = "MIDI Import")
    {
        int ticksPerQuarter = Math.Max(1, midi.DeltaTicksPerQuarterNote);
        double ticksPerSixteenth = ticksPerQuarter / 4.0;

        double bpm = 128.0;
        var noteEvents = new List<(long AbsTime, int NoteNumber, int Velocity, int Channel)>();

        for (int trackIdx = 0; trackIdx < midi.Tracks; trackIdx++)
        {
            foreach (var ev in midi.Events[trackIdx])
            {
                if (ev is TempoEvent tempo && tempo.MicrosecondsPerQuarterNote > 0)
                {
                    bpm = Math.Clamp(60_000_000.0 / tempo.MicrosecondsPerQuarterNote, 40.0, 240.0);
                }
                else if (ev is NoteOnEvent noteOn && noteOn.Velocity > 0)
                {
                    noteEvents.Add((noteOn.AbsoluteTime, noteOn.NoteNumber, noteOn.Velocity, noteOn.Channel));
                }
            }
        }

        // Prefer GM Drum channel (10) if present; otherwise use all NoteOn events
        var drumEvents = noteEvents.Where(n => n.Channel == 10).ToList();
        if (drumEvents.Count == 0)
        {
            drumEvents = noteEvents;
        }

        long maxStep = 0;
        var mapped = new List<(int Track, int Step, int VelocityLevel)>();

        foreach (var ev in drumEvents)
        {
            int step = (int)Math.Round(ev.AbsTime / ticksPerSixteenth);
            if (step < 0 || step >= DrumPattern.MaxSteps) continue;

            if (step > maxStep) maxStep = step;
            int track = MapMidiNoteToTrack(ev.NoteNumber);
            int velLevel = ev.Velocity switch
            {
                >= 105 => 3, // Accent
                >= 55 => 2,  // Normal
                _ => 1       // Ghost
            };
            mapped.Add((track, step, velLevel));
        }

        var pattern = new DrumPattern
        {
            Name = $"MIDI: {patternName}",
            Genre = "MIDI",
            Bpm = Math.Round(bpm),
            SwingPercent = 0,
            StepCount = maxStep >= 16 ? 32 : 16
        };

        foreach (var (track, step, vel) in mapped)
        {
            var cell = pattern.Tracks[track][step];
            if (vel > cell.Velocity)
            {
                cell.Velocity = vel;
                cell.Probability = 100;
                cell.SubSteps = 1;
            }
        }

        return pattern;
    }

    public static int MapMidiNoteToTrack(int midiNote) => midiNote switch
    {
        35 or 36 => (int)DrumTrackType.Kick,
        38 or 40 => (int)DrumTrackType.Snare,
        39 => (int)DrumTrackType.Clap,
        42 or 44 => (int)DrumTrackType.ClosedHat,
        46 or 49 or 51 or 52 or 53 or 55 or 57 or 59 => (int)DrumTrackType.OpenHat,
        41 or 43 or 45 => (int)DrumTrackType.LowTom,
        47 or 48 or 50 => (int)DrumTrackType.HighTom,
        37 => (int)DrumTrackType.Rim,
        56 => (int)DrumTrackType.Cowbell,
        _ => (int)DrumTrackType.FmPerc
    };
}
