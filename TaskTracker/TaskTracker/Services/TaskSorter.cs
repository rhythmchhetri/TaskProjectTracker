using TaskTracker.Models;

namespace TaskTracker.Services;

// Sorting methods for tasks. Each method returns a new sorted copy
public static class TaskSorter
{
    // Manual insertion sort: High priority first. O(n^2)
    public static List<TaskItem> InsertionSortByPriority(IReadOnlyList<TaskItem> tasks)
    {
        List<TaskItem> sorted = new List<TaskItem>(tasks);

        for (int i = 1; i < sorted.Count; i++)
        {
            TaskItem current = sorted[i];
            int j = i - 1;

            // Shift lower priority tasks one place to the right
            while (j >= 0 && sorted[j].Priority < current.Priority)
            {
                sorted[j + 1] = sorted[j];
                j--;
            }

            sorted[j + 1] = current;
        }

        return sorted;
    }

    // Manual insertion sort: earliest due date first. O(n^2)
    public static List<TaskItem> InsertionSortByDueDate(IReadOnlyList<TaskItem> tasks)
    {
        List<TaskItem> sorted = new List<TaskItem>(tasks);

        for (int i = 1; i < sorted.Count; i++)
        {
            TaskItem current = sorted[i];
            int j = i - 1;

            // Shift tasks one place to the right until the spot is found
            while (j >= 0 && sorted[j].DueDate < current.DueDate)
            {
                sorted[j + 1] = sorted[j];
                j--;
            }

            sorted[j + 1] = current;
        }

        return sorted;
    }

    // Built-in sort: High priority first. O(n log n)
    public static List<TaskItem> BuiltInSortByPriority(IReadOnlyList<TaskItem> tasks)
    {
        return tasks.OrderByDescending(t => t.Priority).ToList();
    }

    // Built-in sort: earliest due date first. O(n log n)
    public static List<TaskItem> BuiltInSortByDueDate(IReadOnlyList<TaskItem> tasks)
    {
        return tasks.OrderBy(t => t.DueDate).ToList();
    }
}