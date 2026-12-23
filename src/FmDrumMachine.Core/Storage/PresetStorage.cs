using System.Text.Json;
using System.Text.Json.Serialization;
using FmDrumMachine.Core.Models;

namespace FmDrumMachine.Core.Storage;

public sealed class ProjectPreset
{
    public int FormatVersion { get; set; } = 1;
    public DrumKit Kit { get; set; } = new();
    public DrumPattern Pattern { get; set; } = new();
}

public static class PresetStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static void SaveProject(string filePath, ProjectPreset preset)
    {
        string json = JsonSerializer.Serialize(preset, JsonOptions);
        File.WriteAllText(filePath, json);
    }

    public static ProjectPreset LoadProject(string filePath)
    {
        string json = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<ProjectPreset>(json, JsonOptions)
            ?? throw new InvalidDataException("Invalid preset JSON file.");
    }
}
