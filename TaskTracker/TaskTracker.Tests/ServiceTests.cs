using TaskTracker.Interfaces;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Tests;

// A pretend logger, so tests do not write to the real log file
public class FakeLogger : ILogger
{
    public void Log(string message)
    {
    }
}

[TestClass]
public class ServiceTests
{
    // Makes a new empty folder for each file test
    private static string NewFilePath()
    {
        return Path.Combine(Directory.CreateTempSubdirectory().FullName, "tasks.json");
    }

    private static TaskItem MakeTask(string title, Priority priority, DateTime dueDate)
    {
        return new TaskItem(title, "", dueDate, priority, "Sam");
    }

    [TestMethod]
    public void Load_MissingFile_ReturnsEmptyList()
    {
        JsonTaskRepository repository = new JsonTaskRepository(NewFilePath(), new FakeLogger());

        List<TaskItem> tasks = repository.Load();

        Assert.AreEqual(0, tasks.Count);
    }

    [TestMethod]
    public void Load_BrokenJson_ReturnsEmptyList()
    {
        string path = NewFilePath();
        File.WriteAllText(path, "{ this is not json");
        JsonTaskRepository repository = new JsonTaskRepository(path, new FakeLogger());

        List<TaskItem> tasks = repository.Load();

        Assert.AreEqual(0, tasks.Count);
    }

    [TestMethod]
    public void SaveThenLoad_BugTask_StaysBugTask()
    {
        JsonTaskRepository repository = new JsonTaskRepository(NewFilePath(), new FakeLogger());
        BugTask bug = new BugTask("Crash", "", new DateTime(2027, 1, 10), Priority.High, "Sam", "Open app");

        repository.Save(new List<TaskItem> { bug });
        List<TaskItem> tasks = repository.Load();

        Assert.IsInstanceOfType(tasks[0], typeof(BugTask));
    }

    [TestMethod]
    public void InsertionSortByPriority_MixedTasks_HighFirst()
    {
        DateTime date = new DateTime(2027, 1, 10);
        List<TaskItem> tasks = new List<TaskItem>
        {
            MakeTask("Small", Priority.Low, date),
            MakeTask("Urgent", Priority.High, date),
            MakeTask("Normal", Priority.Medium, date)
        };

        List<TaskItem> sorted = TaskSorter.InsertionSortByPriority(tasks);

        Assert.AreEqual("Urgent", sorted[0].Title);
        Assert.AreEqual("Small", sorted[2].Title);
    }

    [TestMethod]
    public void GetOverdue_DoneTask_IsNotIncluded()
    {
        DateTime today = new DateTime(2027, 1, 10);
        TaskItem late = MakeTask("Late", Priority.Low, today.AddDays(-2));
        TaskItem finished = MakeTask("Finished", Priority.Low, today.AddDays(-2));
        finished.Status = TaskState.Done;

        List<TaskItem> overdue = ReportExporter.GetOverdue(new List<TaskItem> { late, finished }, today);

        Assert.AreEqual(1, overdue.Count);
        Assert.AreEqual("Late", overdue[0].Title);
    }
}