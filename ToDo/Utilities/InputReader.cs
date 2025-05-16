using ToDo.MainEntities;
using Task = ToDo.MainEntities.Task;
using TaskRepository = ToDo.MainEntities.TaskRepository;

namespace ToDo.Utilities;

public class InputReader
{
    public string ReadStringInput()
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
    
    public int ReadIntInput()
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

    public string ReadPathInput()
    {
        while (true)
        {
            string path = ReadStringInput();
            if (path == "0") return "0";
            if (!File.Exists(path))
            {
                Console.WriteLine("Please enter a valid path:");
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

    public int ReadTaskIdInput(Dictionary<int, Task> tasks)
    {
        while (true)
        {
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