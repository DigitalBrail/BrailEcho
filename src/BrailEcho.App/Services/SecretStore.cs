using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace BrailEcho.App.Services;

/// <summary>Stores API credentials encrypted with Windows DPAPI for the current Windows user.</summary>
public sealed class SecretStore
{
    private readonly string _directory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BrailStudio", "BrailEcho", "secrets");

    public SecretStore() => Directory.CreateDirectory(_directory);

    public void Save(string id, string secret)
    {
        if (string.IsNullOrWhiteSpace(secret)) throw new ArgumentException("API key cannot be empty.", nameof(secret));
        var clearBytes = Encoding.UTF8.GetBytes(secret.Trim());
        try
        {
            var encrypted = ProtectedData.Protect(clearBytes, null, DataProtectionScope.CurrentUser);
            var path = GetPath(id);
            var temporary = path + ".tmp";
            File.WriteAllBytes(temporary, encrypted);
            File.Move(temporary, path, true);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(clearBytes);
        }
    }

    public string? Read(string id)
    {
        var path = GetPath(id);
        if (!File.Exists(path)) return null;
        var encrypted = File.ReadAllBytes(path);
        var clearBytes = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
        try { return Encoding.UTF8.GetString(clearBytes); }
        finally { CryptographicOperations.ZeroMemory(clearBytes); }
    }

    public void Delete(string id)
    {
        var path = GetPath(id);
        if (File.Exists(path)) File.Delete(path);
    }

    private string GetPath(string id)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Any(c => !char.IsAsciiLetterOrDigit(c)))
            throw new ArgumentException("Invalid secret identifier.", nameof(id));
        return Path.Combine(_directory, id + ".bin");
    }
}
