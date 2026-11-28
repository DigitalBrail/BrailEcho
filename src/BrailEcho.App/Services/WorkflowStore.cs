using System.IO;
using System.Text.Json;
using BrailEcho.App.Models;

namespace BrailEcho.App.Services;

public sealed class WorkflowStore
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BrailStudio", "BrailEcho", "automations.json");

    public List<AutomationWorkflow> Load()
    {
        if (!File.Exists(_path)) return [];
        try { return JsonSerializer.Deserialize<List<AutomationWorkflow>>(File.ReadAllText(_path)) ?? []; }
        catch (JsonException) { return []; }
    }

    public void Save(IEnumerable<AutomationWorkflow> workflows)
    {
        var directory = Path.GetDirectoryName(_path)!;
        Directory.CreateDirectory(directory);
        var temporary = _path + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(workflows, Options));
        File.Move(temporary, _path, true);
    }
}
