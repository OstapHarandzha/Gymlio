namespace To_Do;

public class TaskManager //UI related class
{
    private TaskRepository _taskRepository;

    public TaskManager(TaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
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
        
        var task = new Task(title, description, deadline);
        _taskRepository.AddTask(task);
        
        Console.WriteLine("Task added successfully");
    }

    public void DisplayTasks()
    {
        var tasks = _taskRepository.GetTasks();
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks were found");
            Program.ShowMenu();
        }

        Console.WriteLine("Here are all the tasks:");
        for (var i = 0; i < tasks.Count; i++) 
        {
            Console.WriteLine($"{i+1}. Title: {tasks[i].Title}; Description: {tasks[i].Description}; Deadline: {tasks[i].Deadline}; IsCompleted: {tasks[i].IsCompleted}");
        }
    }

    public void DeleteTask()
    {
        DisplayTasks();
        Console.WriteLine("Choose the task number (or 0 to return): ");
        var choice = InputReader.ReadIntInput();
        var tasks = _taskRepository.GetTasks();
        
        if (choice == 0)
        {
            return;
        }
        if (choice < 0 || choice > tasks.Count)
        {
            Console.WriteLine("Invalid task number");
        }
        
        _taskRepository.RemoveTask(tasks[(int)(choice-1)]);
        Console.WriteLine("Task deleted successfully");
    }

    public void StartTimer()
    {
        DisplayTasks();
        Console.WriteLine("Choose the task number (or 0 to return): ");
        var choice = InputReader.ReadIntInput();
        var tasks = _taskRepository.GetTasks();
        
        if (choice == 0)
        {
            return;
        }
        if (choice < 0 || choice > tasks.Count)
        {
            Console.WriteLine("Invalid task number");
        }
        
        var selectedTask = tasks[(int)(choice-1)];
        selectedTask.TaskTimer.StartTimerForTask();

        if (selectedTask.TaskTimer.StartTimerForTask())
        {
            Console.WriteLine("Timer started successfully");
        }
        else Console.WriteLine("Timer is already running");
    }
    
    public void StopTimer()
    {
        DisplayTasks();
        Console.WriteLine("Choose the task number (or 0 to return): ");
        var choice = InputReader.ReadIntInput();
        var tasks = _taskRepository.GetTasks();
        
        if (choice == 0)
        {
            return;
        }
        if (choice < 0 || choice > tasks.Count)
        {
            Console.WriteLine("Invalid task number");
        }
        
        var selectedTask = tasks[(int)(choice-1)];
        selectedTask.TaskTimer.StopTimerForTask();
        
        if (!selectedTask.TaskTimer.StopTimerForTask())
        {
            Console.WriteLine(selectedTask.TaskTimer.ToString());
        }
        else Console.WriteLine("Timer ain't running");
    }

    public void MarkAsCompleted()
    {
        DisplayTasks();
        Console.WriteLine("Choose the task number (or 0 to return): ");
        var choice = InputReader.ReadIntInput();
        var tasks = _taskRepository.GetTasks();
        
        if (choice == 0)
        {
            return;
        }
        if (choice < 0 || choice > tasks.Count)
        {
            Console.WriteLine("Invalid task number");
        }

        var selectedTask = tasks[(int)(choice-1)];
        selectedTask.IsCompleted = true;
        Console.WriteLine("Task marked as completed successfully");
    }
}