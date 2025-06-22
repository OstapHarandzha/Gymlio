using System.Text.Json.Serialization;

namespace ToDo.Entities;

public class Assignment
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Deadline { get; set; }
    public bool IsCompleted { get; set; }
    public TimeSpan TimeSpent { get; set; }

    public Assignment(string title, string description, string deadline)
    {
        Title = title;
        Description = description;
        Deadline = deadline;
    }

    [JsonConstructor]
    public Assignment(string title, string description, string deadline, bool isCompleted, TimeSpan timeSpent)
    {
        Title = title;
        Description = description;
        Deadline = deadline;
        IsCompleted = isCompleted;
        TimeSpent = timeSpent;
    }

    public override string ToString()
    {
        var assignmentString = $"Id:{Id}\n" +
                         $"{Title} (Up to: {Deadline})\n" +
                         $"Description: {Description}\n" +
                         $"Status: {(IsCompleted ? "Completed" : "Is not completed")}\n" + 
                         $"Time spent: {TimeSpent}\n" +
                         $"*************************************************************\n";
        return assignmentString;
    }
}