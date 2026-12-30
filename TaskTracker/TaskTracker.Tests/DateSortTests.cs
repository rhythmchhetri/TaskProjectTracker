using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Tests;

[TestClass]
public class DateSortTests
{
    private static TaskItem MakeTask(string title, int day)
    {
        return new TaskItem(title, "", new DateTime(2027, 1, day), Priority.Low, "Sam");
    }

    [TestMethod]
    public void InsertionSortByDueDate_MixedDates_EarliestFirst()
    {
        // Arrange
        List<TaskItem> tasks = new List<TaskItem>
        {
            MakeTask("Later", 20),
            MakeTask("Soonest", 5),
            MakeTask("Middle", 10)
        };

        // Act
        List<TaskItem> sorted = TaskSorter.InsertionSortByDueDate(tasks);

        // Assert
        Assert.AreEqual("Soonest", sorted[0].Title);
        Assert.AreEqual("Later", sorted[2].Title);
    }
}