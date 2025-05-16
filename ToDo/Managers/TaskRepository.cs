using ToDo.Managers;

namespace ToDo.MainEntities;

public class TaskRepository
{
    private JsonManager _jsonManager;

    public TaskRepository(JsonManager jsonManager)
    {
        _jsonManager = jsonManager;
    }

    private Dictionary<int, Task> _tasks = new();
    public int TaskId = 1;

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
        //After I read tasks from file second time during program they get into TaskRepository in the opposite order to their Id order
        //I couldn't find other way to resolve this
        _tasks = _tasks.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
    }
}