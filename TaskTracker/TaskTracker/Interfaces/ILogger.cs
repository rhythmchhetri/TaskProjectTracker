namespace TaskTracker.Interfaces;

// Contract: anything that writes log messages must have a Log method
public interface ILogger
{
    void Log(string message);
}