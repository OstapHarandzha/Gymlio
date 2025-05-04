using System;
using System.ComponentModel.Design;

namespace To_Do;

class Program
{
    static void Main(string[] args)
    {
        Menu:
        Console.WriteLine("Hello User!");
        Console.WriteLine("Choose the option from list below:");
        Console.WriteLine("1.Add a task");
        Console.WriteLine("2.View tasks");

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
        }
    }
}