using System.Text.Json.Serialization;

namespace TaskTracker.Models;

// One task in the tracker. BugTask and FeatureTask inherit from this class.
// The attributes below tell JSON how to save and load each kind of task
[JsonPolymorphic(TypeDiscriminatorPropertyName = "taskType")]
[JsonDerivedType(typeof(TaskItem), "task")]
[JsonDerivedType(typeof(BugTask), "bug")]
[JsonDerivedType(typeof(FeatureTask), "feature")]
public class TaskItem
{
    // Private fields. Only this class can touch them directly
    private string _title = "";
    private string _assignee = "";

    public int Id { get; set; }

    // The Title is checked before it is saved, so it can never be empty
    public string Title
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Title cannot be empty.");
            }
            _title = value.Trim();
        }
    }

    public string Description { get; set; } = "";
    public DateTime DueDate { get; set; }
    public Priority Priority { get; set; }

    // A damaged file can contain "null" here. Store empty text instead
    public string Assignee
    {
        get { return _assignee; }
        set { _assignee = value ?? ""; }
    }

    public TaskState Status { get; set; }

    // Empty constructor. JSON needs it to load tasks from the file
    public TaskItem()
    {
    }

    // Constructor used when the user creates a new task
    public TaskItem(string title, string description, DateTime dueDate, Priority priority, string assignee)
    {
        Title = title;
        Description = description;
        DueDate = dueDate;
        Priority = priority;
        Assignee = assignee;
        Status = TaskState.ToDo; // every new task starts as To Do
    }

    // Every kind of task gives its own label. Child classes replace this method
    public virtual string GetTaskType()
    {
        return "Task";
    }

    // One table row. The numbers set how wide each column is
    public override string ToString()
    {
        return $"{Id,-3} | {GetTaskType(),-7} | {Shorten(Title, 22),-22} | {DueDate:dd/MM/yyyy} | {Priority,-6} | {Shorten(Assignee, 10),-10} | {Status,-10}";
    }

    // Cuts long text so it does not push the columns out of line
    private static string Shorten(string text, int maxLength)
    {
        if (text.Length <= maxLength)
        {
            return text;
        }

        return text.Substring(0, maxLength - 3) + "...";
    }
}