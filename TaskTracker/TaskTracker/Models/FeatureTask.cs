namespace TaskTracker.Models;

// A feature is another special kind of task
public class FeatureTask : TaskItem
{
    // Extra data that only features have
    public int EstimatedHours { get; set; }

    // Empty constructor. We need it later to load tasks from the JSON file
    public FeatureTask()
    {
    }

    public FeatureTask(string title, string description, DateTime dueDate, Priority priority, string assignee, int estimatedHours)
        : base(title, description, dueDate, priority, assignee)
    {
        EstimatedHours = estimatedHours;
    }

    // Replaces the label from TaskItem
    public override string GetTaskType()
    {
        return "Feature";
    }

    // Prints the normal task text, then adds the estimate
    public override string ToString()
    {
        return base.ToString() + $" | Estimate: {EstimatedHours}h";
    }
}