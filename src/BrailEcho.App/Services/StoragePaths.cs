using System.IO;
using Microsoft.Win32;

namespace BrailEcho.App.Services;

/// <summary>
/// Resolves the user-selected Brail Echo data root. The installer writes this
/// per-user registry value; portable runs fall back to LocalAppData.
/// </summary>
public static class StoragePaths
{
    private const string RegistryPath = @"Software\BrailStudio\BrailEcho";
    private const string RegistryValue = "DataDirectory";

    public static string RootDirectory
    {
        get
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryPath, writable: false);
                var configured = key?.GetValue(RegistryValue) as string;
                if (!string.IsNullOrWhiteSpace(configured) && Path.IsPathFullyQualified(configured))
                    return Path.GetFullPath(Environment.ExpandEnvironmentVariables(configured));
            }
            catch (System.Security.SecurityException) { }
            catch (UnauthorizedAccessException) { }

            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BrailStudio", "BrailEcho");
        }
    }

    public static string PluginsDirectory => Path.Combine(RootDirectory, "plugins");
    public static string CacheDirectory => Path.Combine(RootDirectory, "cache");
    public static string LogsDirectory => Path.Combine(RootDirectory, "logs");
}
