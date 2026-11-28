using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using BrailEcho.App.Models;

namespace BrailEcho.App.Services;

/// <summary>Stores separate conversations encrypted with Windows DPAPI for the current user.</summary>
public sealed class ConversationStore
{
    private const int MaximumConversations = 50;
    private const int MaximumMessagesPerConversation = 500;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };
    private string FilePath => Path.Combine(StoragePaths.RootDirectory, "conversations.bin");

    public List<ConversationSession> Load()
    {
        if (!File.Exists(FilePath)) return [];
        byte[]? clear = null;
        try
        {
            clear = ProtectedData.Unprotect(File.ReadAllBytes(FilePath), null, DataProtectionScope.CurrentUser);
            return (JsonSerializer.Deserialize<List<ConversationSession>>(clear) ?? [])
                .Where(c => !string.IsNullOrWhiteSpace(c.Id))
                .Take(MaximumConversations)
                .Select(c =>
                {
                    c.Messages = c.Messages.Where(m => (m.Role is "user" or "assistant") &&
                        !string.IsNullOrWhiteSpace(m.Content)).TakeLast(MaximumMessagesPerConversation).ToList();
                    return c;
                }).ToList();
        }
        catch (Exception ex) when (ex is IOException or CryptographicException or JsonException)
        {
            return [];
        }
        finally { if (clear is not null) CryptographicOperations.ZeroMemory(clear); }
    }

    public void Save(IEnumerable<ConversationSession> conversations)
    {
        Directory.CreateDirectory(StoragePaths.RootDirectory);
        var snapshot = conversations.OrderByDescending(c => c.UpdatedAt).Take(MaximumConversations).ToList();
        foreach (var item in snapshot)
            item.Messages = item.Messages.TakeLast(MaximumMessagesPerConversation).ToList();

        var clear = JsonSerializer.SerializeToUtf8Bytes(snapshot, Options);
        try
        {
            var encrypted = ProtectedData.Protect(clear, null, DataProtectionScope.CurrentUser);
            var temp = FilePath + ".tmp";
            File.WriteAllBytes(temp, encrypted);
            File.Move(temp, FilePath, true);
        }
        finally { CryptographicOperations.ZeroMemory(clear); }
    }
}
