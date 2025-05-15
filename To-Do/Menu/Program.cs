namespace To_Do.Menu;

class Program
{
    public static void ShowMenu()
    {
        var ui = new UiHandler();
        
        string? choice;
        do
        {
            Console.WriteLine("");
            for (int i = 0; i < 50; i++) { Console.Write("*"); }
            Console.WriteLine("");

            Console.WriteLine("Hello User!");
            Console.WriteLine("Choose the option from list below:");
            Console.WriteLine("1.Add a task");
            Console.WriteLine("2.View tasks");
            Console.WriteLine("3.Delete a task");
            Console.WriteLine("4.Start timer for the task");
            Console.WriteLine("5.Stop timer for the task");
            Console.WriteLine("6.Mark a task as completed");
            Console.WriteLine("7.Save tasks to file");
            Console.WriteLine("8.Load tasks from file");
            Console.WriteLine("0.End the program");

            for (int i = 0; i < 50; i++) { Console.Write("*"); }
            Console.WriteLine("");
            
            choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    ui.AddTask();
                    break;
                case "2":
                    ui.DisplayTasks();
                    break;
                case "3":
                    ui.DeleteTask();
                    break;
                case "4":
                    ui.StartTimer();
                    break;
                case "5":
                    ui.StopTimer();
                    break;
                case "6":
                    ui.MarkTaskAsCompleted();
                    break;
                case "7":
                    ui.SaveTasks();
                    break;
                case "8":
                    ui.LoadTasks();
                    break;
            }
        } while (choice != "0");
    }

    private static void Main(string[] args)
    {
        ShowMenu();
    }
}