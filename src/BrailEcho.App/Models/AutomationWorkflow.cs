namespace BrailEcho.App.Models;

public sealed class WorkflowStep
{
    public string ActionId { get; set; } = "";
    public string Name { get; set; } = "";
}

public sealed class AutomationWorkflow
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "New workflow";
    public List<WorkflowStep> Steps { get; set; } = [];
}
