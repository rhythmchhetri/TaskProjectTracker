using System.Text.Json;
using System.Text.Json.Serialization;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Services;

// Saves and loads tasks as a JSON file
public class JsonTaskRepository : IRepository<TaskItem>
{
    private readonly string _filePath;
    private readonly ILogger _logger;

    // Settings: readable JSON with indents, and enums written as words like "High"
    private readonly JsonSerializerOptions _options = new JsonSerializerOptions
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public JsonTaskRepository(string filePath, ILogger logger)
    {
        _filePath = filePath;
        _logger = logger;
    }

    // Writes all tasks to the file
    public void Save(IEnumerable<TaskItem> items)
    {
        List<TaskItem> tasks = items.ToList();

        try
        {
            string? folder = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string json = JsonSerializer.Serialize(tasks, _options);
            File.WriteAllText(_filePath, json);
            _logger.Log($"Saved {tasks.Count} tasks to file.");
        }
        catch (IOException ex)
        {
            _logger.Log("Saving tasks failed: " + ex.Message);
            throw;
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.Log("Saving tasks failed, no permission: " + ex.Message);
            throw;
        }
    }

    // Reads all tasks from the file. A missing or bad file never crashes the app
    public List<TaskItem> Load()
    {
        if (!File.Exists(_filePath))
        {
            _logger.Log("Tasks file not found. Starting with an empty list.");
            return new List<TaskItem>();
        }

        try
        {
            string json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                _logger.Log("Tasks file is empty. Starting with an empty list.");
                return new List<TaskItem>();
            }

            List<TaskItem>? tasks = JsonSerializer.Deserialize<List<TaskItem>>(json, _options);
            List<TaskItem> result = tasks ?? new List<TaskItem>();

            _logger.Log($"Loaded {result.Count} tasks from file.");
            return result;
        }
        catch (JsonException ex)
        {
            return HandleBadFile("Tasks file is malformed: " + ex.Message);
        }
        catch (ArgumentException ex)
        {
            return HandleBadFile("Tasks file has invalid data: " + ex.Message);
        }
        catch (IOException ex)
        {
            _logger.Log("Loading tasks failed: " + ex.Message);
            return new List<TaskItem>();
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.Log("Loading tasks failed, no permission: " + ex.Message);
            return new List<TaskItem>();
        }
    }

    // Logs the problem, keeps a copy of the bad file, and returns an empty list
    private List<TaskItem> HandleBadFile(string message)
    {
        _logger.Log(message);

        try
        {
            File.Copy(_filePath, _filePath + ".bad", true);
        }
        catch (IOException)
        {
            // If the backup copy fails, we ignore it. The app must keep running
        }
        catch (UnauthorizedAccessException)
        {
            // Same here
        }

        return new List<TaskItem>();
    }
}   