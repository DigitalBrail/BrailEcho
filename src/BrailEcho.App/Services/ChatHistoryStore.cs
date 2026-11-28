using System.IO;
using System.Text.Json;
using BrailEcho.App.Models;

namespace BrailEcho.App.Services;

/// <summary>Persists the current AI conversation locally for the current Windows user.</summary>
public sealed class ChatHistoryStore
{
    private const int MaximumMessages = 500;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _directory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BrailStudio", "BrailEcho");
    private string FilePath => Path.Combine(_directory, "chat-history.json");

    public List<ChatMessage> Load()
    {
        if (!File.Exists(FilePath)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<ChatMessage>>(File.ReadAllText(FilePath))?
                .Where(m => m.Role is "user" or "assistant" && !string.IsNullOrWhiteSpace(m.Content))
                .TakeLast(MaximumMessages)
                .ToList() ?? [];
        }
        catch (JsonException) { return []; }
        catch (IOException) { return []; }
    }

    public void Save(IEnumerable<ChatMessage> messages)
    {
        Directory.CreateDirectory(_directory);
        var snapshot = messages.TakeLast(MaximumMessages).ToList();
        var temporary = FilePath + ".tmp";
        File.WriteAllText(temporary, JsonSerializer.Serialize(snapshot, JsonOptions));
        File.Move(temporary, FilePath, true);
    }

    public void Clear()
    {
        if (File.Exists(FilePath)) File.Delete(FilePath);
    }
}
