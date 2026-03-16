namespace LlmIntegrationDemo.Models;

/// <summary>
/// Represents a work item (Task, Objective, Stream, etc.) with hierarchical context
/// </summary>
public class WorkItem
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public WorkItemType Type { get; set; }
    public WorkItem? Parent { get; set; }
    public List<WorkItem> Predecessors { get; set; } = new();
    public List<WorkItem> Successors { get; set; } = new();
}

public enum WorkItemType
{
    Stream,
    Objective,
    Task,
    Defect
}
