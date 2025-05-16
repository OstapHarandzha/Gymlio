using System.Text.Json.Serialization;
using Microsoft.VisualBasic;
using To_Do.Managers;

namespace To_Do.MainEntities;

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Deadline { get; set; }
    public bool IsCompleted { get; set; } = false;
    public TimeSpan TimeSpent { get; set; }

    public Task(string title, string description, string deadline)
    {
        Title = title;
        Description = description;
        Deadline = deadline;
    }

    [JsonConstructor]
    public Task(string title, string description, string deadline, bool isCompleted, TimeSpan timeSpent)
    {
        Title = title;
        Description = description;
        Deadline = deadline;
        IsCompleted = isCompleted;
        TimeSpent = timeSpent;
    }

    public override string ToString()
    {
        var taskString = $"Id:{Id}\n" +
                         $"{Title} (Up to: {Deadline})\n" +
                         $"Description: {Description}\n" +
                         $"Status: {(IsCompleted ? "Completed" : "Is not completed")}\n" + 
                         $"Time spent: {TaskTimerManager.GetTimerStatus(Id)}\n" +
                         $"*************************************************************\n";
        return taskString;
    }
}