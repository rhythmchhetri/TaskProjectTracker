namespace TaskTracker.Interfaces;

// Contract for saving and loading items. T is the kind of item, for example TaskItem
public interface IRepository<T>
{
    void Save(IEnumerable<T> items);
    List<T> Load();
}