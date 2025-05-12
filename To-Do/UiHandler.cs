namespace To_Do;

public class UiHandler
{
    private TaskManager _taskManager;
    private TaskTimerManager _timerManager;
    
    public UiHandler()
    {
        _taskManager = new TaskManager();
        _timerManager = new TaskTimerManager();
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
            DisplayTasks();
            Console.WriteLine("Choose the task number to delete (or 0 to return): ");
            var choice = InputReader.ReadIntInput();
            var tasks = TaskRepository.GetTasks();
            
            if (choice == 0)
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

    public void DisplayTasks()
    {
        var tasks = TaskRepository.GetTasks();
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found");
            return;
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            try
            {
                var task = tasks[i];
                Console.WriteLine($"{i + 1}. {task.Title} - {task.Description} (Deadline: {task.Deadline})");
                if (task.IsCompleted)
                {
                    Console.WriteLine("   Status: Completed");
                }
                else
                {
                    Console.WriteLine("   Status: In Progress");
                }

                Console.WriteLine($"   Time spent: {TaskTimerManager.GetTimerStatus(task.TimerId)}");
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
        
    }
    
    public void MarkTaskAsCompleted()
    {
        while (true)
        {
            DisplayTasks();
            Console.WriteLine("Choose the task number (or 0 to return): ");
            var choice = InputReader.ReadIntInput();
            var tasks = TaskRepository.GetTasks();
            
            if (choice == 0)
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
            DisplayTasks();
            Console.WriteLine("Choose the task number (or 0 to return): ");
            var choice = InputReader.ReadIntInput();
            var tasks = TaskRepository.GetTasks();
            
            if (choice == 0)
            {
                return;
            }
            if (choice < 0 || choice > tasks.Count)
            {
                Console.WriteLine("Invalid task number");
                continue;
            }
            
            var selectedTask = tasks[choice-1];
            if (_timerManager.StartTimer(selectedTask.TimerId))
            {
                Console.WriteLine("Timer started successfully");
            }
            else 
            {
                Console.WriteLine("Timer is already running");
            }
            break;
        }
    }
    
    public void StopTimer()
    {
        while (true)
        {
            DisplayTasks();
            Console.WriteLine("Choose the task number (or 0 to return): ");
            var choice = InputReader.ReadIntInput();
            var tasks = TaskRepository.GetTasks();
            
            if (choice == 0)
            {
                return;
            }
            if (choice < 0 || choice > tasks.Count)
            {
                Console.WriteLine("Invalid task number");
                continue;
            }
            
            var selectedTask = tasks[choice-1];
            if (_timerManager.StopTimer(selectedTask.TimerId))
            {
                Console.WriteLine("Timer stopped successfully");
            }
            else 
            {
                Console.WriteLine("Timer ain't running");
            }
            break;
        }
    }
}













