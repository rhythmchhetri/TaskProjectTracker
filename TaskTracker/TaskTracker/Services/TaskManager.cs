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

    // Everyone who wants to hear about status changes
    private readonly List<ITaskObserver> _observers = new List<ITaskObserver>();

    // Everything this class needs is passed in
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

    // Adds a class to the list of observers
    public void Subscribe(ITaskObserver observer)
    {
        _observers.Add(observer);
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

    // Changes a status, tells the observers, and saves. Returns false if the ID does not exist
    public bool UpdateStatus(int id, TaskState newStatus)
    {
        TaskItem? task = _project.GetTaskById(id);

        if (task == null || !_project.UpdateStatus(id, newStatus))
        {
            _logger.Log($"Status update failed: no task with ID {id}");
            return false;
        }

        NotifyObservers(task);
        SaveTasks();
        return true;
    }

    private void NotifyObservers(TaskItem task)
    {
        foreach (ITaskObserver observer in _observers)
        {
            observer.OnStatusChanged(task);
        }
    }

    // Writes all tasks to the file
    private void SaveTasks()
    {
        _repository.Save(_project.Tasks);
    }
}