using TaskTracker.Interfaces;
using TaskTracker.Models;
using TaskTracker.Services;

ILogger logger = Logger.Instance;
logger.Log("Application started.");

string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "tasks.json");
IRepository<TaskItem> repository = new JsonTaskRepository(filePath, logger);

Project project = new Project("My Project");
TaskManager manager = new TaskManager(project, repository, logger);
manager.Subscribe(new StatusLogObserver(logger));
manager.LoadTasks();

ConsoleMenu menu = new ConsoleMenu(manager, logger);
menu.Run();

logger.Log("Application closed.");