using ToDo.MainEntities;
using TaskRepository = ToDo.MainEntities.TaskRepository;

namespace ToDo.Utilities;

public static class InputReader
{
    public static string ReadStringInput()
    {
        while (true)
        {
            var input = Console.ReadLine();
            input = input?.Trim();
        
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input is empty. Please, try again.");
                continue;
            }
            return input;
        }
    }
    
    public static int ReadIntInput()
    {
        while (true)
        {
            var input = Console.ReadLine();
            input = input?.Trim();
        
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input is empty. Please enter a number:");
                continue;
            }   

            if (int.TryParse(input, out var intResult))
            {
                return intResult;
            }

            Console.WriteLine("Please enter a valid number:");
        }
    }

    public static string ReadPathInput()
    {
        while (true)
        {
            string path = ReadStringInput();
            if (path == "0") return "0";
            if (!path.Contains("."))
            {
                Console.WriteLine("Please enter a valid path with extension:");
                continue;
            }
            if (path.Length > 20)
            {
                Console.WriteLine("Path is too long. Please, try again.");
                continue;
            }
            return path;
        }
    }

    public static int ReadTaskIdInput()
    {
        while (true)
        {
            var tasks = TaskRepository.GetTasks();
            int choice = ReadIntInput();
            if (choice == 0) return 0; 
            if (choice < 0 || !tasks.ContainsKey(choice))
            {
                Console.WriteLine("Invalid task id");
                continue;
            }
            return choice;
        }
        
    }

}