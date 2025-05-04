using System;
using System.ComponentModel.Design;

namespace To_Do;

class Program
{
    static void Main(string[] args)
    {
        Menu:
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
        
        for (int i = 0; i < 50; i++) { Console.Write("*"); }
        Console.WriteLine("");
        
        string choice = Console.ReadLine();
        switch (choice)
        {
            case "0":
                break;
            case "1":
                TaskManager.AddTask();
                goto Menu;
            case "2":
                TaskManager.DisplayTasks();
                goto Menu;
            case "3":
                TaskManager.DeleteTask();
                goto Menu;
            case "4":
                TaskManager.StartTimer();
                goto Menu;
            case "5":
                TaskManager.StopTimer();
                goto Menu;
        }
    }
}