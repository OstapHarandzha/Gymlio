using To_Do.Managers;

namespace To_Do.MainEntities;

public static class TaskRepository
{
    private static Dictionary<int, Task> _tasks = new Dictionary<int, Task>();
    public static int TaskId = 1;

    public static int AddTask(Task task)
    {
        var taskId = TaskId++;
        task.Id = taskId;
        _tasks.Add(taskId, task);
        return taskId;
    }

    public static void RemoveTask(Task task)
    {
        _tasks.Remove(task.Id);
    }

    public static Dictionary<int, Task> GetTasks()
    {
        return _tasks;
    }
    
    public static void SortTasks()
    {
        //After I read tasks from file second time during program they get into TaskRepository in the opposite order to their Id order
        //I couldn't find other way to resolve this
        _tasks = _tasks.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
    }
}