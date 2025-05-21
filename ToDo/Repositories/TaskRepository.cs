using Task = ToDo.Entities.Task;

namespace ToDo.Repositories;

public class TaskRepository
{
    private Dictionary<int, Task> _tasks = new();
    private int _taskId = 1;

    public int AddTask(Task task)
    {
        var taskId = _taskId++;
        task.Id = taskId;
        _tasks.Add(taskId, task);
        return taskId;
    }

    public void RemoveTask(Task task)
    {
        _tasks.Remove(task.Id);
    }

    public Dictionary<int, Task> GetTasks()
    {
        return _tasks;
    }
    
    public void SortTasks()
    {
        _tasks = _tasks.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
    }
}