using System.Globalization;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services;

// Shows the menu and reacts to what the user types
public class ConsoleMenu
{
    private readonly Project _project;
    private readonly ILogger _logger;

    // The project and the logger are passed in from Program.cs. The menu does not create them
    public ConsoleMenu(Project project, ILogger logger)
    {
        _project = project;
        _logger = logger;
    }

    // Keeps showing the menu until the user chooses 0
    public void Run()
    {
        bool running = true;

        while (running)
        {
            ShowMenu();
            string? choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddTask();
                    break;
                case "2":
                    ViewTasks();
                    break;
                case "3":
                    UpdateTaskStatus();
                    break;
                case "4":
                case "5":
                case "6":
                    Console.WriteLine("This feature is coming soon.");
                    break;
                case "0":
                    Console.WriteLine("Goodbye.");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please enter a number from 0 to 6.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine("===== Task & Project Tracker =====");
        Console.WriteLine("1. Add task");
        Console.WriteLine("2. View all tasks");
        Console.WriteLine("3. Update task status");
        Console.WriteLine("4. Search tasks");
        Console.WriteLine("5. Sort tasks");
        Console.WriteLine("6. Export report");
        Console.WriteLine("0. Exit");
        Console.Write("Choose an option: ");
    }

    // Asks the user for task details and adds the task
    private void AddTask()
    {
        int type = ReadTaskType();

        string title = ReadRequiredText("Title: ");

        Console.Write("Description (optional): ");
        string description = Console.ReadLine() ?? "";

        DateTime dueDate = ReadDate();
        Priority priority = ReadPriority();
        string assignee = ReadRequiredText("Assignee: ");

        // Extra questions that only bugs and features have
        string steps = "";
        int hours = 0;

        if (type == 2)
        {
            steps = ReadRequiredText("Steps to reproduce: ");
        }
        else if (type == 3)
        {
            hours = ReadPositiveNumber("Estimated hours: ");
        }

        try
        {
            TaskItem task;

            if (type == 2)
            {
                task = new BugTask(title, description, dueDate, priority, assignee, steps);
            }
            else if (type == 3)
            {
                task = new FeatureTask(title, description, dueDate, priority, assignee, hours);
            }
            else
            {
                task = new TaskItem(title, description, dueDate, priority, assignee);
            }

            _project.AddTask(task);
            Console.WriteLine($"{task.GetTaskType()} added with ID {task.Id}.");
            _logger.Log($"Task created: ID {task.Id}, {task.GetTaskType()}, \"{task.Title}\", assigned to {task.Assignee}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Could not add task: " + ex.Message);
            _logger.Log("Task creation failed: " + ex.Message);
        }
    }

    // Prints every task in the project
    private void ViewTasks()
    {
        if (_project.Tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        foreach (TaskItem task in _project.Tasks)
        {
            Console.WriteLine(task);
        }
    }

    // Lets the user pick a task and change its status
    private void UpdateTaskStatus()
    {
        if (_project.Tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        ViewTasks();
        Console.WriteLine();

        int id = ReadNumber("Enter the ID of the task to update: ");
        TaskState newStatus = ReadStatus();

        bool updated = _project.UpdateStatus(id, newStatus);

        if (updated)
        {
            Console.WriteLine($"Task {id} is now {newStatus}.");
            _logger.Log($"Status updated: task {id} is now {newStatus}");
        }
        else
        {
            Console.WriteLine($"No task found with ID {id}.");
            _logger.Log($"Status update failed: no task with ID {id}");
        }
    }

    // Keeps asking until the user types something that is not empty
    private string ReadRequiredText(string label)
    {
        while (true)
        {
            Console.Write(label);
            string? text = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(text))
            {
                return text.Trim();
            }

            Console.WriteLine("This cannot be empty.");
        }
    }

    // Keeps asking until the user types a whole number
    private int ReadNumber(string label)
    {
        while (true)
        {
            Console.Write(label);
            string? text = Console.ReadLine();

            if (int.TryParse(text, out int number))
            {
                return number;
            }

            Console.WriteLine("Invalid number. Please type a whole number.");
        }
    }

    // Keeps asking until the user types a whole number bigger than 0
    private int ReadPositiveNumber(string label)
    {
        while (true)
        {
            int number = ReadNumber(label);

            if (number > 0)
            {
                return number;
            }

            Console.WriteLine("The number must be bigger than 0.");
        }
    }

    // Keeps asking until the user types a real date like 25/12/2026
    private DateTime ReadDate()
    {
        while (true)
        {
            Console.Write("Due date (dd/MM/yyyy): ");
            string? text = Console.ReadLine();

            if (DateTime.TryParseExact(text, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                return date;
            }

            Console.WriteLine("Invalid date. Example: 25/12/2026");
        }
    }

    // Keeps asking until the user picks 1, 2 or 3
    private int ReadTaskType()
    {
        while (true)
        {
            Console.Write("Task type (1 = Normal task, 2 = Bug, 3 = Feature): ");
            string? text = Console.ReadLine();

            if (text == "1") return 1;
            if (text == "2") return 2;
            if (text == "3") return 3;

            Console.WriteLine("Invalid type. Enter 1, 2 or 3.");
        }
    }

    // Keeps asking until the user picks 1, 2 or 3
    private Priority ReadPriority()
    {
        while (true)
        {
            Console.Write("Priority (1 = Low, 2 = Medium, 3 = High): ");
            string? text = Console.ReadLine();

            if (text == "1") return Priority.Low;
            if (text == "2") return Priority.Medium;
            if (text == "3") return Priority.High;

            Console.WriteLine("Invalid priority. Enter 1, 2 or 3.");
        }
    }

    // Keeps asking until the user picks 1, 2 or 3
    private TaskState ReadStatus()
    {
        while (true)
        {
            Console.Write("New status (1 = To Do, 2 = In Progress, 3 = Done): ");
            string? text = Console.ReadLine();

            if (text == "1") return TaskState.ToDo;
            if (text == "2") return TaskState.InProgress;
            if (text == "3") return TaskState.Done;

            Console.WriteLine("Invalid status. Enter 1, 2 or 3.");
        }
    }
}