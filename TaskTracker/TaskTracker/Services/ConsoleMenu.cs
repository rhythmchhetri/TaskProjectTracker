using TaskTracker.Models;

namespace TaskTracker.Services;

// Shows the menu and reacts to what the user types
public class ConsoleMenu
{
    private Project _project = new Project("My Project");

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
                case "2":
                case "3":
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
}