using System.Globalization;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services;

// Shows the menu and reacts to what the user types. Screen work only
public class ConsoleMenu
{
    private readonly TaskManager _manager;
    private readonly ILogger _logger;
    private readonly ReportExporter _exporter;

    // The manager and the logger are passed in from Program.cs
    public ConsoleMenu(TaskManager manager, ILogger logger)
    {
        _manager = manager;
        _logger = logger;
        _exporter = new ReportExporter(logger);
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
                    SearchTasks();
                    break;
                case "5":
                    SortTasks();
                    break;
                case "6":
                    ExportReport();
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
            // The factory picks the right class for the chosen type
            TaskItem task = TaskItemFactory.Create(type, title, description, dueDate, priority, assignee, steps, hours);

            _manager.AddTask(task);
            Console.WriteLine($"{task.GetTaskType()} added with ID {task.Id}.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Could not add task: " + ex.Message);
            _logger.Log("Task creation failed: " + ex.Message);
        }
        catch (IOException ex)
        {
            Console.WriteLine("Task added, but it could not be saved: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Task added, but there is no permission to save: " + ex.Message);
        }
    }

    // Prints every task
    private void ViewTasks()
    {
        if (_manager.Tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        PrintTasks(_manager.Tasks);
    }

    // Lets the user pick a task and change its status
    private void UpdateTaskStatus()
    {
        if (_manager.Tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        ViewTasks();
        Console.WriteLine();

        int id = ReadNumber("Enter the ID of the task to update: ");
        TaskState newStatus = ReadStatus();

        try
        {
            if (_manager.UpdateStatus(id, newStatus))
            {
                Console.WriteLine($"Task {id} is now {newStatus}.");
            }
            else
            {
                Console.WriteLine($"No task found with ID {id}.");
            }
        }
        catch (IOException ex)
        {
            Console.WriteLine("Status changed, but it could not be saved: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Status changed, but there is no permission to save: " + ex.Message);
        }
    }

    // Lets the user search by ID, assignee or title
    private void SearchTasks()
    {
        if (_manager.Tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        Console.Write("Search by (1 = ID, 2 = Assignee, 3 = Title word): ");
        string? choice = Console.ReadLine();

        List<TaskItem> results = new List<TaskItem>();

        if (choice == "1")
        {
            int id = ReadNumber("ID: ");
            TaskItem? found = TaskSearcher.FindById(_manager.Tasks, id);

            if (found != null)
            {
                results.Add(found);
            }
        }
        else if (choice == "2")
        {
            string name = ReadRequiredText("Assignee: ");
            results = TaskSearcher.SearchByAssignee(_manager.Tasks, name);
        }
        else if (choice == "3")
        {
            string word = ReadRequiredText("Title word: ");
            results = TaskSearcher.SearchByTitle(_manager.Tasks, word);
        }
        else
        {
            Console.WriteLine("Invalid choice. Enter 1, 2 or 3.");
            return;
        }

        if (results.Count == 0)
        {
            Console.WriteLine("No matching tasks.");
            return;
        }

        PrintTasks(results);
    }

    // Lets the user sort by priority or due date, with a manual or built-in sort
    private void SortTasks()
    {
        if (_manager.Tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        Console.Write("Sort by (1 = Priority, 2 = Due date): ");
        string? field = Console.ReadLine();

        if (field != "1" && field != "2")
        {
            Console.WriteLine("Invalid choice. Enter 1 or 2.");
            return;
        }

        Console.Write("Method (1 = Manual insertion sort, 2 = Built-in sort): ");
        string? method = Console.ReadLine();

        if (method != "1" && method != "2")
        {
            Console.WriteLine("Invalid choice. Enter 1 or 2.");
            return;
        }

        List<TaskItem> sorted;

        if (field == "1" && method == "1")
        {
            sorted = TaskSorter.InsertionSortByPriority(_manager.Tasks);
        }
        else if (field == "1")
        {
            sorted = TaskSorter.BuiltInSortByPriority(_manager.Tasks);
        }
        else if (method == "1")
        {
            sorted = TaskSorter.InsertionSortByDueDate(_manager.Tasks);
        }
        else
        {
            sorted = TaskSorter.BuiltInSortByDueDate(_manager.Tasks);
        }

        PrintTasks(sorted);
    }

    // Saves overdue and upcoming tasks into a CSV file
    private void ExportReport()
    {
        string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "report.csv");

        try
        {
            int count = _exporter.Export(_manager.Tasks, filePath, DateTime.Today);
            Console.WriteLine($"Report saved with {count} task(s).");
            Console.WriteLine(filePath);
        }
        catch (IOException ex)
        {
            Console.WriteLine("Could not save the report. Close it in Excel and try again.");
            _logger.Log("Report export failed: " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("No permission to save the report.");
            _logger.Log("Report export failed: " + ex.Message);
        }
    }

    // Prints a list of tasks, one per line
    private void PrintTasks(IReadOnlyList<TaskItem> tasks)
    {
        // Column headings. The widths match the ones in TaskItem.ToString()
        Console.WriteLine($"{"ID",-3} | {"Type",-7} | {"Title",-22} | {"Due date",-10} | {"Prio",-6} | {"Assignee",-10} | {"Status",-10} | Details");
        Console.WriteLine(new string('-', 95));

        foreach (TaskItem task in tasks)
        {
            Console.WriteLine(task);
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