using TaskTracker.Interfaces;

namespace TaskTracker.Services;

// Writes log messages to a text file.
// Singleton pattern: only one Logger object exists in the whole program
public class Logger : ILogger
{
    // The one and only Logger. It is created once, when the program starts
    private static readonly Logger _instance = new Logger();

    private readonly string _filePath;

    // Private constructor: nobody outside can write "new Logger()"
    private Logger()
    {
        _filePath = Path.Combine(AppContext.BaseDirectory, "Data", "log.txt");
    }

    // Everyone gets the logger through this property
    public static Logger Instance
    {
        get { return _instance; }
    }

    // Adds one line with the time and the message to the end of log.txt
    public void Log(string message)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";

        try
        {
            string? folder = Path.GetDirectoryName(_filePath);
            if (folder != null)
            {
                Directory.CreateDirectory(folder);
            }

            File.AppendAllText(_filePath, line + Environment.NewLine);
        }
        catch (IOException ex)
        {
            // Logging must never crash the app
            Console.WriteLine("Warning: could not write to the log file. " + ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("Warning: no permission to write the log file. " + ex.Message);
        }
    }
}