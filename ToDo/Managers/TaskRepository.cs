using Task = ToDo.Entities.Task;

namespace ToDo.Managers;

public class TaskRepository
{
    private JsonManager _jsonManager;

    public TaskRepository(JsonManager jsonManager)
    {
        _jsonManager = jsonManager;
    }

    private Dictionary<int, Task> _tasks = new();
    public int TaskId { get; private set; } = 1;

    public int AddTask(Task task)
    {
        var taskId = TaskId++;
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
        //Unfortunately changing jsonManager didn't resolve order problem
        //I guess the problem occurs because of the way I store tasks - in dictionary which is unordered
        //And using foreach loop results in unpredictable order of items unless sorted
        
        _tasks = _tasks.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
    }
}