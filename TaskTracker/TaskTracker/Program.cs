using TaskTracker.Interfaces;
using TaskTracker.Models;
using TaskTracker.Services;

ILogger logger = Logger.Instance;
logger.Log("Application started.");

Project project = new Project("My Project");
ConsoleMenu menu = new ConsoleMenu(project, logger);
menu.Run();

logger.Log("Application closed.");