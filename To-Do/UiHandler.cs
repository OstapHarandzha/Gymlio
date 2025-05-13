namespace To_Do;

public class UiHandler
{
    private TaskManager _taskManager;
    private TaskTimerManager _timerManager;
    private FileManager _fileManager;
    
    public UiHandler()
    {
        _taskManager = new TaskManager();
        _timerManager = new TaskTimerManager();
        _fileManager = new FileManager();
    }
    
    public void AddTask()
    {
        Console.WriteLine("Title:");
        var title = InputReader.ReadStringInput();
        
        Console.WriteLine("Description:");
        var description = InputReader.ReadStringInput();
        
        Console.WriteLine("Deadline in format dd.mm.yyyy: (! for today's date)");
        var deadline = InputReader.ReadStringInput();
        if (deadline == "!") { deadline = DateTime.Now.ToString("dd.MM.yyyy"); }
        
        _taskManager.AddTask(title, description, deadline);
        Console.WriteLine("Task added successfully!");
    }

    public void DeleteTask()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            Console.WriteLine("Choose the task number to delete (or 0 to return): ");
            var choice = InputReader.ReadIntInput();
            var tasks = TaskRepository.GetTasks();
            
            if (choice == 0 || tasks.Count == 0)
            {
                return;
            }
            if (choice < 0 || choice > tasks.Count)
            {
                Console.WriteLine("Invalid task number");
                continue;
            }
            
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

        for (int i = 0; i < tasks.Count; i++)
        {
            try
            {
                var task = tasks[i];
                Console.WriteLine($"{i + 1}. {task.ToString()}");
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
            Console.WriteLine("Choose the task number (or 0 to return): ");
            var choice = InputReader.ReadIntInput();
            var tasks = TaskRepository.GetTasks();
            
            if (choice == 0 || tasks.Count == 0)
            {
                return;
            }
            if (choice < 0 || choice > tasks.Count)
            {
                Console.WriteLine("Invalid task number");
                continue;
            }
            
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
            Console.WriteLine("Choose the task number (or 0 to return): ");
            var choice = InputReader.ReadIntInput();
            var tasks = TaskRepository.GetTasks();
            
            if (choice == 0 || tasks.Count == 0)
            {
                return;
            }
            if (choice < 0 || choice > tasks.Count)
            {
                Console.WriteLine("Invalid task number");
                continue;
            }
            
            var selectedTask = tasks[choice-1];
            Console.WriteLine(_timerManager.StartTimer(selectedTask.TimerId) ? "Timer started successfully" : "Timer is already running");
            break;
        }
    }
    
    public void StopTimer()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            Console.WriteLine("Choose the task number (or 0 to return): ");
            var choice = InputReader.ReadIntInput();
            var tasks = TaskRepository.GetTasks();
            
            if (choice == 0 || tasks.Count == 0)
            {
                return;
            }
            if (choice < 0 || choice > tasks.Count)
            {
                Console.WriteLine("Invalid task number");
                continue;
            }
            
            var selectedTask = tasks[choice-1];
            Console.WriteLine(_timerManager.StopTimer(selectedTask.TimerId) ? "Timer stopped successfully" : "Timer ain't running");
            break;
        }
    }

    public void SaveTask()
    {
        while (true)
        {
            if (!DisplayTasks()) return;
            Console.WriteLine("Choose the task number (or 0 to return):");
            var taskChoice = InputReader.ReadIntInput();
            if (taskChoice == 0) return;
            Console.WriteLine("Choose the file location (or 0 to return):");
            var filePath = InputReader.ReadStringInput();
            if (filePath == "0") return;
            var tasks = TaskRepository.GetTasks();
            
            if (tasks.Count == 0)
            {
                return;
            }
            if (taskChoice < 0 || taskChoice > tasks.Count)
            {
                Console.WriteLine("Invalid task number");
                continue;
            }
            
            var selectedTask = tasks[taskChoice-1];
            _fileManager.AppendTask(filePath, selectedTask.ToString());
            Console.WriteLine("Task saved successfully");
            break;
        }
    }
}


