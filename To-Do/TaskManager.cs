namespace To_Do;

public class TaskManager
{
    private static List<Task> tasks = new List<Task>();
    public static void AddTask()
    {
        Console.WriteLine("Please write task's details below:");
        Console.WriteLine("Title:");
        string title = Console.ReadLine();
        Console.WriteLine("Description:");
        string description = Console.ReadLine();
        Console.WriteLine("Deadline: (in format: 04.29.2025)");
        string deadline = Console.ReadLine();
        
        Task task = new Task(title, description, deadline);

        tasks.Add(task);
    }

    public static void DisplayTasks()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks were found");
        }

        Console.WriteLine("Here are all the tasks:");
        for (int i = 0; i < tasks.Count; i++) 
        {
            Console.WriteLine($"{i+1}. Title: {tasks[i].Title}; Description: {tasks[i].Description}; Deadline: {tasks[i].Deadline}");
        }
    }

    void UpdateTask()
    {
    }

    void DeleteTask()
    {
    }

    void GetAllTasks()
    {
    }

    void GetTaskById()
    {
    }
}