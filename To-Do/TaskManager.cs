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
        Console.WriteLine("Deadline: (in format: DD.MM.YYYY), \"!\" for today's date");
        string deadline = Console.ReadLine();
        if (deadline == "!") { deadline = DateTime.Now.ToString("dd.MM.yyyy"); }
        
        Task task = new Task(title, description, deadline);

        tasks.Add(task);
        Console.WriteLine("Task added successfully");
    }

    public static void DisplayTasks()
    {
        if (tasks.Count == 0) { Console.WriteLine("No tasks were found"); return; }

        Console.WriteLine("Here are all the tasks:");
        for (int i = 0; i < tasks.Count; i++) 
        {
            Console.WriteLine($"{i+1}. Title: {tasks[i].Title}; Description: {tasks[i].Description}; Deadline: {tasks[i].Deadline}");
        }
    }
    
    public static void DeleteTask()
    {
        if (tasks.Count == 0) { Console.WriteLine("No tasks were found"); return; }
        DisplayTasks();
        Console.WriteLine("Choose what task you would like to delete and write it's number:");
        Console.WriteLine("Write 0 to return to the console");
        int choice = Convert.ToInt32((Console.ReadLine()));
        if (choice == 0) { return; }

        tasks.Remove(tasks[choice-1]);
    }

    void UpdateTask()
    {
    }

    void GetAllTasks()
    {
    }

    void GetTaskById()
    {
    }
}