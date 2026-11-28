using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using BrailEcho.App.Models;

namespace BrailEcho.App.Services;

/// <summary>Persists the current AI conversation encrypted with Windows DPAPI for the current user.</summary>
public sealed class ChatHistoryStore
{
    private const int MaximumMessages = 500;
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _directory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BrailStudio", "BrailEcho");
    private string FilePath => Path.Combine(_directory, "chat-history.bin");

    public List<ChatMessage> Load()
    {
        if (!File.Exists(FilePath)) return [];
        byte[]? clearBytes = null;
        try
        {
            var encrypted = File.ReadAllBytes(FilePath);
            clearBytes = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
            return JsonSerializer.Deserialize<List<ChatMessage>>(clearBytes)?
                .Where(m => (m.Role is "user" or "assistant") && !string.IsNullOrWhiteSpace(m.Content))
                .TakeLast(MaximumMessages)
                .ToList() ?? [];
        }
        catch (JsonException) { return []; }
        catch (IOException) { return []; }
        catch (CryptographicException) { return []; }
        finally
        {
            if (clearBytes is not null) CryptographicOperations.ZeroMemory(clearBytes);
        }
    }

    public void Save(IEnumerable<ChatMessage> messages)
    {
        Directory.CreateDirectory(_directory);
        var snapshot = messages.TakeLast(MaximumMessages).ToList();
        var clearBytes = JsonSerializer.SerializeToUtf8Bytes(snapshot, JsonOptions);
        try
        {
            var encrypted = ProtectedData.Protect(clearBytes, null, DataProtectionScope.CurrentUser);
            var temporary = FilePath + ".tmp";
            File.WriteAllBytes(temporary, encrypted);
            File.Move(temporary, FilePath, true);
        }
        finally { CryptographicOperations.ZeroMemory(clearBytes); }
    }

    public void Clear()
    {
        if (File.Exists(FilePath)) File.Delete(FilePath);
    }
}
