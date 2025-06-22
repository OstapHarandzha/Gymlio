namespace ToDo.Menu;

class Program
{
    private static async Task ShowMenu()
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
            Console.WriteLine("1.Add an assignment");
            Console.WriteLine("2.View assignments");
            Console.WriteLine("3.Delete an assignment");
            Console.WriteLine("4.Start timer for the assignment");
            Console.WriteLine("5.Stop timer for the assignment");
            Console.WriteLine("6.Mark an assignment as completed");
            Console.WriteLine("7.Save assignments to file");
            Console.WriteLine("8.Load assignments from file");
            Console.WriteLine("9 Multi-threading simulation");
            Console.WriteLine("0.End the program");

            for (int i = 0; i < 50; i++) { Console.Write("*"); }
            Console.WriteLine("");
            
            choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    ui.AddAssignment();
                    break;
                case "2":
                    ui.DisplayAssignments();
                    break;
                case "3":
                    ui.DeleteAssignment();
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
                    ui.SaveAssignments();
                    break;
                case "8":
                    ui.LoadAssignments();
                    break;
                case "9":
                    await ui.RunSimulationAsync();
                    break;
            }
        } while (choice != "0");
    }

    private static async Task Main(string[] args)
    {
        await ShowMenu();
    }
}