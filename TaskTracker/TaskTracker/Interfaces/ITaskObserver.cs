using TaskTracker.Models;

namespace TaskTracker.Interfaces;

// Observer pattern: any class that wants to hear about status changes uses this
public interface ITaskObserver
{
    void OnStatusChanged(TaskItem task);
}