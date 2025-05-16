using ToDo.MainEntities;
using MainEntities_Task = ToDo.MainEntities.Task;
using Task = ToDo.MainEntities.Task;

namespace ToDo.Managers;

public class TaskManager
{
    private readonly JsonManager _jsonManager = new();
    private readonly FileManager _fileManager = new();
    
    public void AddTask(string title, string description, string deadline)
    {
        var task = new MainEntities_Task(title, description, deadline);
        TaskTimerManager.CreateTimer();
        task.Id = TaskRepository.AddTask(task);
    }

    public void DeleteTask(int choice)
    {
        var tasks = TaskRepository.GetTasks();
        TaskTimerManager.RemoveTimer(tasks[choice].Id);
        TaskRepository.RemoveTask(tasks[choice]);
    }

    public void MarkTaskAsCompleted(int choice)
    {
        var tasks = TaskRepository.GetTasks();
        var selectedTask = tasks[choice];
        selectedTask.IsCompleted = true;
    }

    public void LoadTask(string title, string description, string deadline, bool isCompleted, TimeSpan timeSpent)
    {
        var task = new MainEntities_Task(title, description, deadline, isCompleted, timeSpent);
        var timer = TaskTimerManager.CreateTimer();
        timer.ElapsedTime = timeSpent;
        task.Id = TaskRepository.AddTask(task);
    }

    public void SaveTasks(string filePath)
    {
        var tasks = TaskRepository.GetTasks();
        var tasksJson = _jsonManager.SerializeObject(tasks.Values);
        _fileManager.AppendString(filePath, tasksJson);
    }

    public void LoadTasks(string filePath)
    {
        var oldTasks = TaskRepository.GetTasks();
        
        var tasksJson = _fileManager.ReadFile(filePath);
        var newTasks = _jsonManager.DeserializeObject<List<MainEntities_Task>>(tasksJson);
        
        if (oldTasks.Count != 0)
        {
            foreach (var task in oldTasks)
            {
                TaskRepository.RemoveTask(task.Value);
            }
        }
        
        foreach (var task in newTasks)
        {
            LoadTask(task.Title, task.Description, task.Deadline, task.IsCompleted, task.TimeSpent);
        }
        
        TaskRepository.SortTasks();
    }
}