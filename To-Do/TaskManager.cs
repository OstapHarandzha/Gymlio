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
        var title = InputReader.ReadTitle();
        var description = InputReader.ReadDescription();
        var deadline = InputReader.ReadDeadline();
        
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
        var choice = InputReader.ReadTaskChoice();
        if (choice == 0) return;
        
        var tasks = _taskRepository.GetTasks();
        _taskRepository.RemoveTask(tasks[choice-1]);
        Console.WriteLine("Task deleted successfully");
    }

    public void StartTimer()
    {
        DisplayTasks();
        var choice = InputReader.ReadTaskChoice();
        if (choice == 0) { return; }
        
        var tasks = _taskRepository.GetTasks();
        var selectedTask = tasks[choice-1];
        selectedTask.StartTimer();

        if (selectedTask.StartTimer())
        {
            Console.WriteLine("Timer started successfully");
        }
        else Console.WriteLine("Timer is already running");
    }
    
    public void StopTimer()
    {
        DisplayTasks();
        var choice = InputReader.ReadTaskChoice();
        if (choice == 0) { return; }
        
        var tasks = _taskRepository.GetTasks();
        var selectedTask = tasks[choice-1];
        selectedTask.StopTimer();
        
        if (!selectedTask.StopTimer())
        {
            Console.WriteLine($"Timer stopped successfully. Elapsed time on that task is: {(int)selectedTask.TaskTimer.ElapsedTime.TotalHours}h {selectedTask.TaskTimer.ElapsedTime.Minutes}m {selectedTask.TaskTimer.ElapsedTime.Seconds}s");
        } // I am not sure is it worth moving all the UI from Timer class if we get that long expressions
        else Console.WriteLine("Timer ain't running");
    }

    public void MarkAsCompleted()
    {
        DisplayTasks();
        var choice = InputReader.ReadTaskChoice();
        if (choice == 0) { return; }
        
        var tasks = _taskRepository.GetTasks();
        var selectedTask = tasks[choice-1];
        selectedTask.IsCompleted = true;
        Console.WriteLine("Task marked as completed successfully");
    }
}