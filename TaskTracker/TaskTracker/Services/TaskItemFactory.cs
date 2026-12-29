using TaskTracker.Models;

namespace TaskTracker.Services;

// Factory pattern: the only place that decides which kind of task to create
public static class TaskItemFactory
{
    // type: 1 = normal task, 2 = bug, 3 = feature
    public static TaskItem Create(int type, string title, string description, DateTime dueDate,
        Priority priority, string assignee, string steps, int hours)
    {
        switch (type)
        {
            case 1:
                return new TaskItem(title, description, dueDate, priority, assignee);
            case 2:
                return new BugTask(title, description, dueDate, priority, assignee, steps);
            case 3:
                return new FeatureTask(title, description, dueDate, priority, assignee, hours);
            default:
                throw new ArgumentException("Unknown task type: " + type);
        }
    }
}