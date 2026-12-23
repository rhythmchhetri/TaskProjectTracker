using TaskTracker.Models;
using TaskTracker.Services;

Project project = new Project("My Project");
ConsoleMenu menu = new ConsoleMenu(project);
menu.Run();