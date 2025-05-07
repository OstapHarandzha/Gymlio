namespace To_Do;

public class InputReader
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
    
    public static int? ReadIntInput()
    {
        while (true)
        {
            var input = Console.ReadLine();
            input = input?.Trim();
        
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Input is empty. Please enter a number:"); //are uses of WriteLine like that allowed outside of UI class? They are pretty reusable I guess
                continue;
            }

            if (int.TryParse(input, out var intResult))
            {
                return intResult;
            }

            Console.WriteLine("Please enter a valid number:");
            continue; // in this case I am told that 'continue' is redundant, but should I leave it here to maintain better readability?
        }
    } 
}