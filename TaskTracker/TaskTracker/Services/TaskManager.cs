using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services;

// The brain of the app. The menu talks to this class.
// This class talks to the project, the file and the log
public class TaskManager
{
    private readonly Project _project;
    private readonly IRepository<TaskItem> _repository;
    private readonly ILogger _logger;

    // Everything this class needs is passed in. It does not create anything itself
    public TaskManager(Project project, IRepository<TaskItem> repository, ILogger logger)
    {
        _project = project;
        _repository = repository;
        _logger = logger;
    }

    // Read-only view of the tasks
    public IReadOnlyList<TaskItem> Tasks
    {
        get { return _project.Tasks; }
    }

    // Loads the saved tasks from the file. Call this once when the app starts
    public void LoadTasks()
    {
        List<TaskItem> savedTasks = _repository.Load();
        _project.LoadTasks(savedTasks);
    }

    // Adds a task, writes a log line, and saves the file
    public void AddTask(TaskItem task)
    {
        _project.AddTask(task);
        _logger.Log($"Task created: ID {task.Id}, {task.GetTaskType()}, \"{task.Title}\", assigned to {task.Assignee}");
        SaveTasks();
    }

    // Changes a status, writes a log line, and saves the file. Returns false if the ID does not exist
    public bool UpdateStatus(int id, TaskState newStatus)
    {
        bool updated = _project.UpdateStatus(id, newStatus);

        if (updated)
        {
            _logger.Log($"Status updated: task {id} is now {newStatus}");
            SaveTasks();
        }
        else
        {
            _logger.Log($"Status update failed: no task with ID {id}");
        }

        return updated;
    }

    // Writes all tasks to the file
    private void SaveTasks()
    {
        _repository.Save(_project.Tasks);
    }
}