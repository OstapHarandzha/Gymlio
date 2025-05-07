using System;
using System.ComponentModel.Design;

namespace To_Do;

class Program
{
    public static void ShowMenu()
    {
        TaskRepository taskRepository = new TaskRepository();
        TaskManager taskManager = new TaskManager(taskRepository);
        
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
            Console.WriteLine("0.End the program");

            for (int i = 0; i < 50; i++) { Console.Write("*"); }
            Console.WriteLine("");
            
            choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    taskManager.AddTask();
                    break;
                case "2":
                    taskManager.DisplayTasks();
                    break;
                case "3":
                    taskManager.DeleteTask();
                    break;
                case "4":
                    taskManager.StartTimer();
                    break;
                case "5":
                    taskManager.StopTimer();
                    break;
                case "6":
                    taskManager.MarkAsCompleted();
                    break;
            }
        } while (choice != "0");
    }

    static void Main(string[] args)
    {
        ShowMenu();
    }
}