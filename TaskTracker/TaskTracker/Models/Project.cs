namespace TaskTracker.Models;

// A project holds a list of tasks
public class Project
{
    // The list is private. Other code can read it but not change it directly
    private List<TaskItem> _tasks = new List<TaskItem>();

    public string Name { get; set; }

    // Read-only view of the tasks
    public IReadOnlyList<TaskItem> Tasks
    {
        get { return _tasks; }
    }

    public Project(string name)
    {
        Name = name;
    }

    // Gives the task the next free ID and adds it to the list
    public void AddTask(TaskItem task)
    {
        if (task == null)
        {
            throw new ArgumentNullException(nameof(task), "Task cannot be null.");
        }

        // Next ID = biggest ID so far + 1. The first task gets ID 1
        int nextId = 1;
        if (_tasks.Count > 0)
        {
            nextId = _tasks.Max(t => t.Id) + 1;
        }

        task.Id = nextId;
        _tasks.Add(task);
    }

    // Finds a task by ID. Returns null if there is no such task
    public TaskItem? GetTaskById(int id)
    {
        foreach (TaskItem task in _tasks)
        {
            if (task.Id == id)
            {
                return task;
            }
        }
        return null;
    }

    // Removes a task by ID. Returns true if it was removed
    public bool RemoveTask(int id)
    {
        TaskItem? task = GetTaskById(id);
        if (task == null)
        {
            return false;
        }

        _tasks.Remove(task);
        return true;
    }

    // Changes the status of a task. Returns false if the ID does not exist
    public bool UpdateStatus(int id, TaskState newStatus)
    {
        TaskItem? task = GetTaskById(id);
        if (task == null)
        {
            return false;
        }

        task.Status = newStatus;
        return true;
    }
}