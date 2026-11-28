using System.Diagnostics;

namespace BrailEcho.App.Services;

/// <summary>Small allow-listed local command set. User text is never passed to a shell.</summary>
public sealed class CommandService
{
    public bool TryExecute(string input, out string response)
    {
        var command = input.Trim().ToLowerInvariant();
        switch (command)
        {
            case "help":
            case "what can you do":
                response = "I can open Calculator, Notepad, and your default browser, tell you the time or date, and chat through your configured AI provider.";
                return true;
            case "open calculator":
            case "calculator":
                Start("calc.exe");
                response = "Opening Calculator.";
                return true;
            case "open notepad":
            case "notepad":
                Start("notepad.exe");
                response = "Opening Notepad.";
                return true;
            case "open browser":
            case "open web browser":
                Process.Start(new ProcessStartInfo("https://www.google.com") { UseShellExecute = true });
                response = "Opening your default browser.";
                return true;
            case "what time is it":
            case "time":
                response = $"It's {DateTime.Now:t}.";
                return true;
            case "what is the date":
            case "what's the date":
            case "date":
                response = $"Today is {DateTime.Now:D}.";
                return true;
            default:
                response = "";
                return false;
        }
    }

    private static void Start(string executable) =>
        Process.Start(new ProcessStartInfo(executable) { UseShellExecute = true });
}
