using BrailEcho.App.Models;

namespace BrailEcho.App.Services;

/// <summary>Runs only known, explicitly registered local workflow actions.</summary>
public sealed class AutomationService(CommandService commands)
{
    public IReadOnlyList<string> Run(IEnumerable<WorkflowStep> steps)
    {
        var results = new List<string>();
        foreach (var step in steps)
        {
            var command = step.ActionId switch
            {
                "open-calculator" => "open calculator",
                "open-notepad" => "open notepad",
                "open-browser" => "open browser",
                "open-explorer" => "open file explorer",
                "open-task-manager" => "open task manager",
                "open-settings" => "open settings",
                "open-downloads" => "open downloads",
                _ => throw new InvalidOperationException($"Unknown automation action: {step.ActionId}")
            };
            if (!commands.TryExecute(command, out var result))
                throw new InvalidOperationException($"Action failed: {step.Name}");
            results.Add(result);
        }
        return results;
    }
}
