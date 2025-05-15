using To_Do.Exceptions;
using To_Do.MainEntities;
using To_Do.Managers;
using To_Do.Utilities;
using Task = To_Do.MainEntities.Task;

namespace To_Do.Menu;

public class UiHandler
{
    private readonly TaskManager _taskManager = new();
    private readonly TaskTimerManager _timerManager = new();

    public void AddTask()
    {
        Console.WriteLine("Title:");
        var title = InputValidator.ReadStringInput();
        
        Console.WriteLine("Description:");
        var description = InputValidator.ReadStringInput();
        
        Console.WriteLine("Deadline in format dd.mm.yyyy: (! for today's date)");
        var deadline = InputValidator.ReadStringInput();
        if (deadline == "!") { deadline = DateTime.Now.ToString("dd.MM.yyyy"); }
        
        _taskManager.AddTask(title, description, deadline);
        Console.WriteLine("Task added successfully!");
    }

    public void DeleteTask()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            Console.WriteLine("Choose the task id (or 0 to return): ");
            var choice = InputValidator.ReadTaskIdInput();
            if (choice == 0) return;
            
            _taskManager.DeleteTask(choice);
            Console.WriteLine("Task deleted successfully!");
            break;
        }
    }

    public bool DisplayTasks()
    {
        var tasks = TaskRepository.GetTasks();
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
            Console.WriteLine("Choose the task id (or 0 to return): ");
            var choice = InputValidator.ReadTaskIdInput();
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
            var tasks = TaskRepository.GetTasks();
            Console.WriteLine("Choose the task id (or 0 to return): ");
            var choice = InputValidator.ReadTaskIdInput();
            if (choice == 0) return;
            
            var selectedTask = tasks[choice];

            Console.WriteLine(_timerManager.StartTimer(selectedTask.Id) ? "Timer started successfully" : "Timer is already running");
            break;
        }
    }
    
    public void StopTimer()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            var tasks = TaskRepository.GetTasks();
            Console.WriteLine("Choose the task id (or 0 to return): ");
            var choice = InputValidator.ReadTaskIdInput();
            if (choice == 0) return;
            
            var selectedTask = tasks[choice];
            
            Console.WriteLine(_timerManager.StopTimer(selectedTask.Id) ? "Timer stopped successfully" : "Timer ain't running");
            break;
        }
    }

    public void SaveTasks()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            Console.WriteLine("Choose the file location (or 0 to return):");
            var filePath = InputValidator.ReadPathInput();
            if (filePath == "0") return;

            _taskManager.SaveTasks(filePath);
            Console.WriteLine("All tasks saved successfully");
            break;
        }
    }
    
    public void LoadTasks()
    {
        Console.WriteLine("Choose the file location (or 0 to return):");
        var filePath = InputValidator.ReadPathInput();
        if (filePath == "0") return;
        
        _taskManager.LoadTasks(filePath);
        Console.WriteLine("All tasks loaded successfully");
    }
}


