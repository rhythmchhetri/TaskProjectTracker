using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services;

// An observer that writes a log line when a task status changes
public class StatusLogObserver : ITaskObserver
{
    private readonly ILogger _logger;

    public StatusLogObserver(ILogger logger)
    {
        _logger = logger;
    }

    public void OnStatusChanged(TaskItem task)
    {
        _logger.Log($"Status updated: task {task.Id} is now {task.Status}");
    }
}