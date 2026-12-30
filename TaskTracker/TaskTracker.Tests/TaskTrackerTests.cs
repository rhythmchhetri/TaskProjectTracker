using Microsoft.VisualStudio.TestTools.UnitTesting;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Tests;

// Each test has three parts: Arrange (set up), Act (do it), Assert (check it)
[TestClass]
public class TaskTrackerTests
{
    // Helper that makes a simple task, so the tests stay short
    private static TaskItem MakeTask(string title)
    {
        return new TaskItem(title, "", new DateTime(2027, 1, 10), Priority.Low, "Sam");
    }

    [TestMethod]
    public void AddTask_TwoTasks_GetsIdsOneAndTwo()
    {
        Project project = new Project("Test");
        TaskItem first = MakeTask("First");
        TaskItem second = MakeTask("Second");

        project.AddTask(first);
        project.AddTask(second);

        Assert.AreEqual(1, first.Id);
        Assert.AreEqual(2, second.Id);
    }

    [TestMethod]
    public void Title_Empty_ThrowsArgumentException()
    {
        Assert.ThrowsExactly<ArgumentException>(() => MakeTask(""));
    }

    [TestMethod]
    public void UpdateStatus_UnknownId_ReturnsFalse()
    {
        Project project = new Project("Test");

        bool result = project.UpdateStatus(99, TaskState.Done);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void FindById_ExistingId_ReturnsThatTask()
    {
        Project project = new Project("Test");
        project.AddTask(MakeTask("First"));
        project.AddTask(MakeTask("Second"));

        TaskItem? found = TaskSearcher.FindById(project.Tasks, 2);

        Assert.IsNotNull(found);
        Assert.AreEqual("Second", found.Title);
    }

    [TestMethod]
    public void Create_TypeTwo_ReturnsBugTask()
    {
        TaskItem task = TaskItemFactory.Create(2, "Crash", "", new DateTime(2027, 1, 10),
            Priority.High, "Sam", "Open app", 0);

        Assert.IsInstanceOfType(task, typeof(BugTask));
    }
}