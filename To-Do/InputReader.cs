namespace To_Do;

public static class InputReader
{
    public static string? ReadStringInput()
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
}