namespace TaskTracker.Models;

// A bug is a special kind of task. It inherits everything from TaskItem
public class BugTask : TaskItem
{
    // Extra data that only bugs have
    public string StepsToReproduce { get; set; } = "";

    // Empty constructor. We need it later to load tasks from the JSON file
    public BugTask()
    {
    }

    // The base(...) part sends the common data up to the TaskItem constructor
    public BugTask(string title, string description, DateTime dueDate, Priority priority, string assignee, string stepsToReproduce)
        : base(title, description, dueDate, priority, assignee)
    {
        StepsToReproduce = stepsToReproduce;
    }

    // Replaces the label from TaskItem
    public override string GetTaskType()
    {
        return "Bug";
    }

    // Prints the normal task text, then adds the bug steps
    public override string ToString()
    {
        return base.ToString() + $" | Steps: {StepsToReproduce}";
    }
}