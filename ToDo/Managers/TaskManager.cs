using ToDo.Repositories;
using Task = ToDo.Entities.Task;

namespace ToDo.Managers;

public class TaskManager
{
    private readonly JsonManager _jsonManager;
    private readonly TaskRepository _taskRepository;
    private readonly TimerRepository _timerRepository;
    private const string FilePath = "Tasks.json";

    public TaskManager(JsonManager jsonManager, TaskRepository taskRepository, TimerRepository timerRepository)
    {
        _jsonManager = jsonManager;
        _taskRepository = taskRepository;
        _timerRepository = timerRepository;
    }

    public void AddTask(string title, string description, string deadline)
    {
        var task = new Task(title, description, deadline);
        var taskId = _taskRepository.AddTask(task);
        _timerRepository.CreateTimer(taskId);
    }
    
    private void AddTask(string title, string description, string deadline, bool isCompleted, TimeSpan timeSpent)
    {
        var task = new Task(title, description, deadline, isCompleted, timeSpent);
        var taskId = _taskRepository.AddTask(task);
        var timer = _timerRepository.CreateTimer(taskId);
        timer.ElapsedTime = timeSpent;
    }

    public void DeleteTask(int choice)
    {
        var tasks = _taskRepository.GetTasks();
        _timerRepository.RemoveTimer(tasks[choice].Id);
        _taskRepository.RemoveTask(tasks[choice]);
    }

    public void MarkTaskAsCompleted(int choice)
    {
        var tasks = _taskRepository.GetTasks();
        var selectedTask = tasks[choice];
        selectedTask.IsCompleted = true;
    }

    public void SaveTasks()
    {
        var tasks = _taskRepository.GetTasks();
        _jsonManager.Serialize(FilePath, tasks.Values);
    }

    public void LoadTasks()
    {
        var newTasks = _jsonManager.Deserialize<List<Task>>(FilePath);
        
        foreach (var task in newTasks!)
        {
            AddTask(task.Title, task.Description, task.Deadline, task.IsCompleted, task.TimeSpent);
        }
        
        _taskRepository.SortTasks();
    }
    
    public bool StartTimer(int taskId)
    {
        var timer = _timerRepository.GetTimer(taskId);
        return timer.StartTimer();
    }
    
    public bool StopTimer(int taskId)
    {
        var timer = _timerRepository.GetTimer(taskId);
        var result = timer.StopTimer();
        var tasks = _taskRepository.GetTasks();
        tasks[taskId].TimeSpent = timer.ElapsedTime;
        return result;
    }
}