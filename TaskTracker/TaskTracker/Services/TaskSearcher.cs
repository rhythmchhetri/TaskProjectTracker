using TaskTracker.Models;

namespace TaskTracker.Services;

// Search methods for tasks
public static class TaskSearcher
{
    // Linear search: checks every task one by one. O(n)
    public static List<TaskItem> SearchByAssignee(IReadOnlyList<TaskItem> tasks, string name)
    {
        List<TaskItem> matches = new List<TaskItem>();

        foreach (TaskItem task in tasks)
        {
            if (task.Assignee.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(task);
            }
        }

        return matches;
    }

    // Linear search for a word inside the title. O(n)
    public static List<TaskItem> SearchByTitle(IReadOnlyList<TaskItem> tasks, string keyword)
    {
        List<TaskItem> matches = new List<TaskItem>();

        foreach (TaskItem task in tasks)
        {
            if (task.Title.Contains(keyword.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                matches.Add(task);
            }
        }

        return matches;
    }

    // Binary search by ID: halves the list each step. O(log n) for the search itself.
    // It only works on a sorted list, so we sort a copy by ID first (that costs O(n log n))
    public static TaskItem? FindById(IReadOnlyList<TaskItem> tasks, int id)
    {
        List<TaskItem> sorted = new List<TaskItem>(tasks);
        sorted.Sort((a, b) => a.Id.CompareTo(b.Id));

        int low = 0;
        int high = sorted.Count - 1;

        while (low <= high)
        {
            int middle = (low + high) / 2;

            if (sorted[middle].Id == id)
            {
                return sorted[middle];
            }

            if (sorted[middle].Id < id)
            {
                low = middle + 1; // the ID is in the right half
            }
            else
            {
                high = middle - 1; // the ID is in the left half
            }
        }

        return null; // not found
    }
}