using ToDo.MainEntities;
using MainEntities_Task = ToDo.MainEntities.Task;
using Task = ToDo.MainEntities.Task;

namespace ToDo.Managers;

public class TaskManager
{
    private readonly JsonManager _jsonManager;
    private readonly TaskRepository _taskRepository;
    private readonly TaskTimerManager _taskTimerManager;

    public TaskManager(JsonManager jsonManager, TaskRepository taskRepository, TaskTimerManager taskTimerManager)
    {
        _jsonManager = jsonManager;
        _taskRepository = taskRepository;
        _taskTimerManager = taskTimerManager;
    }

    public void AddTask(string title, string description, string deadline)
    {
        var task = new MainEntities_Task(title, description, deadline);
        _taskTimerManager.CreateTimer();
        task.Id = _taskRepository.AddTask(task);
    }

    public void DeleteTask(int choice)
    {
        var tasks = _taskRepository.GetTasks();
        _taskTimerManager.RemoveTimer(tasks[choice].Id);
        _taskRepository.RemoveTask(tasks[choice]);
    }

    public void MarkTaskAsCompleted(int choice)
    {
        var tasks = _taskRepository.GetTasks();
        var selectedTask = tasks[choice];
        selectedTask.IsCompleted = true;
    }

    public void LoadTask(string title, string description, string deadline, bool isCompleted, TimeSpan timeSpent)
    {
        var task = new MainEntities_Task(title, description, deadline, isCompleted, timeSpent);
        var timer = _taskTimerManager.CreateTimer();
        timer.ElapsedTime = timeSpent;
        task.Id = _taskRepository.AddTask(task);
    }

    public void SaveTasks(string filePath)
    {
        var tasks = _taskRepository.GetTasks();
        var tasksJson = _jsonManager.Serialize(tasks.Values);
        File.AppendAllText(filePath, tasksJson + Environment.NewLine);
    }

    public void LoadTasks(string filePath)
    {
        var oldTasks = _taskRepository.GetTasks();
        
        var tasksJson = File.ReadAllText(filePath);
        var newTasks = _jsonManager.Deserialize<List<MainEntities_Task>>(tasksJson);
        
        if (oldTasks.Count != 0)
        {
            foreach (var task in oldTasks)
            {
                _taskRepository.RemoveTask(task.Value);
            }
        }
        
        foreach (var task in newTasks)
        {
            LoadTask(task.Title, task.Description, task.Deadline, task.IsCompleted, task.TimeSpent);
        }
        
        _taskRepository.SortTasks();
    }
}