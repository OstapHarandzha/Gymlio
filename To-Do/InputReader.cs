namespace To_Do;

public class InputReader
{
    public static string? ReadTitle()
    {
        Console.WriteLine("Title:");
        return Console.ReadLine();
    }

    public static string? ReadDescription()
    {
        Console.WriteLine("Description:");
        return Console.ReadLine();
    }

    public static string? ReadDeadline()
    {
        Console.WriteLine("Deadline: (! for today's date)");
        return Console.ReadLine();
    }

    public static int ReadTaskChoice()
    {
        Console.WriteLine("Choose the task number (or 0 to return): ");
        return Convert.ToInt32(Console.ReadLine()); //Using Convert.ToInt as in case of improper input it will be considered as 0
    }
}