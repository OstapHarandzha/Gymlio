namespace To_Do;

public static class TaskRepository
{
    private static List<Task> _tasks = new List<Task>();

    public static void AddTask(Task task)
    {
        _tasks.Add(task);
    }

    public static void RemoveTask(Task task)
    {
        _tasks.Remove(task);
    }

    public static List<Task> GetTasks()
    {
        return _tasks;
    }
}