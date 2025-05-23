using ToDo.Exceptions;
using ToDo.Managers;
using ToDo.Repositories;
using ToDo.Utilities;
using Task = ToDo.Entities.Task;

namespace ToDo.Menu;

public class UiHandler
{
    private readonly InputReader _inputReader = new();
    private readonly TaskRepository _taskRepository;
    private readonly TaskManager _taskManager;

    public UiHandler()
    {
        var logger = new Logger();
        var jsonManager = new JsonManager(logger);
        _taskRepository = new TaskRepository();
        var timerRepository = new TimerRepository();
        _taskManager = new TaskManager(jsonManager, _taskRepository, timerRepository);
        
    }

    public void AddTask()
    {
        Console.WriteLine("Title:");
        var title = _inputReader.ReadStringInput();
        
        Console.WriteLine("Description:");
        var description = _inputReader.ReadStringInput();
        
        Console.WriteLine("Deadline in format dd.mm.yyyy: (! for today's date)");
        var deadline = _inputReader.ReadStringInput();
        if (deadline == "!") { deadline = DateTime.Now.ToString("dd.MM.yyyy"); }
        
        _taskManager.AddTask(title, description, deadline);
        Console.WriteLine("Task added successfully!");
    }

    public void DeleteTask()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            var tasks = _taskRepository.GetTasks();
            Console.WriteLine("Choose the task id (or 0 to return): ");
            var choice = _inputReader.ReadTaskIdInput(tasks);
            if (choice == 0) return;
            
            _taskManager.DeleteTask(choice);
            Console.WriteLine("Task deleted successfully!");
            break;
        }
    }

    public bool DisplayTasks()
    {
        var tasks = _taskRepository.GetTasks();
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found");
            return false;
        }

        var iterator = 1;
        foreach (var task in tasks.Values)
        {
            try
            {
                Console.WriteLine($"{iterator}. {task}");
                iterator++;
            }
            catch (TimerOperationException e)
            {
                Console.WriteLine(e.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        return true;
        
    }
    
    public void MarkTaskAsCompleted()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            var tasks = _taskRepository.GetTasks();
            Console.WriteLine("Choose the task id (or 0 to return): ");
            var choice = _inputReader.ReadTaskIdInput(tasks);
            if (choice == 0) return;
            
            _taskManager.MarkTaskAsCompleted(choice);
            Console.WriteLine("Task marked as completed successfully");
            break;
        }
    }

    public void StartTimer()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            var tasks = _taskRepository.GetTasks();
            Console.WriteLine("Choose the task id (or 0 to return): ");
            var choice = _inputReader.ReadTaskIdInput(tasks);
            if (choice == 0) return;
            
            var selectedTask = tasks[choice];

            Console.WriteLine(_taskManager.StartTimer(selectedTask.Id) ? "Timer started successfully" : "Timer is already running");
            break;
        }
    }
    
    public void StopTimer()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            var tasks = _taskRepository.GetTasks();
            Console.WriteLine("Choose the task id (or 0 to return): ");
            var choice = _inputReader.ReadTaskIdInput(tasks);
            if (choice == 0) return;
            
            var selectedTask = tasks[choice];
            
            Console.WriteLine(_taskManager.StopTimer(selectedTask.Id) ? "Timer stopped successfully" : "Timer ain't running");
            break;
        }
    }

    public void SaveTasks()
    {
        _taskManager.SaveTasks();
        Console.WriteLine("All tasks saved successfully");
    }
    
    public void LoadTasks()
    {
        _taskManager.LoadTasks();
        Console.WriteLine("All tasks loaded successfully");
    }
}


