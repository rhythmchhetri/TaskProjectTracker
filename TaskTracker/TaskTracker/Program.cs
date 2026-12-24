using TaskTracker.Models;
using TaskTracker.Services;

Logger.Instance.Log("Application started.");

Project project = new Project("My Project");
ConsoleMenu menu = new ConsoleMenu(project);
menu.Run();

Logger.Instance.Log("Application closed.");