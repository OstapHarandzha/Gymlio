namespace To_Do;

public class TaskRepository
{
    private List<Task> _tasks = new List<Task>();

    public void AddTask(Task task)
    {
        _tasks.Add(task);
    }

    public void RemoveTask(Task task)
    {
        _tasks.Remove(task);
    }

    public List<Task> GetTasks()
    {
        return _tasks;
    }
}