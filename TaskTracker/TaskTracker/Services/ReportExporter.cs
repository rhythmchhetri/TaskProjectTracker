using System.Globalization;
using System.Text;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services;

// Writes a CSV report of overdue and upcoming tasks
public class ReportExporter
{
    private readonly ILogger _logger;

    public ReportExporter(ILogger logger)
    {
        _logger = logger;
    }

    // Overdue = the due date has passed and the task is not Done
    public static List<TaskItem> GetOverdue(IReadOnlyList<TaskItem> tasks, DateTime today)
    {
        return tasks
            .Where(t => t.Status != TaskState.Done && t.DueDate.Date < today.Date)
            .OrderBy(t => t.DueDate)
            .ToList();
    }

    // Upcoming = due from today up to the next 7 days and not Done
    public static List<TaskItem> GetUpcoming(IReadOnlyList<TaskItem> tasks, DateTime today)
    {
        return tasks
            .Where(t => t.Status != TaskState.Done
                        && t.DueDate.Date >= today.Date
                        && t.DueDate.Date <= today.Date.AddDays(7))
            .OrderBy(t => t.DueDate)
            .ToList();
    }

    // Writes the report file and returns how many tasks are in it
    public int Export(IReadOnlyList<TaskItem> tasks, string filePath, DateTime today)
    {
        List<TaskItem> overdue = GetOverdue(tasks, today);
        List<TaskItem> upcoming = GetUpcoming(tasks, today);

        StringBuilder csv = new StringBuilder();
        csv.AppendLine("Section,ID,Type,Title,DueDate,Priority,Assignee,Status");

        foreach (TaskItem task in overdue)
        {
            csv.AppendLine(ToCsvLine("Overdue", task));
        }

        foreach (TaskItem task in upcoming)
        {
            csv.AppendLine(ToCsvLine("Upcoming", task));
        }

        string? folder = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        File.WriteAllText(filePath, csv.ToString());

        int count = overdue.Count + upcoming.Count;
        _logger.Log($"Report exported: {overdue.Count} overdue, {upcoming.Count} upcoming.");
        return count;
    }

    // Turns one task into one row of the CSV file
    private static string ToCsvLine(string section, TaskItem task)
    {
        string date = task.DueDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        return string.Join(",",
            section,
            task.Id,
            task.GetTaskType(),
            Quote(task.Title),
            date,
            task.Priority,
            Quote(task.Assignee),
            task.Status);
    }

    // Puts text in quotes, so a comma inside it does not split the column
    private static string Quote(string text)
    {
        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }
}