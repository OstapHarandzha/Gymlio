namespace To_Do;

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Deadline { get; set; }
    public bool IsCompleted { get; set; } = false;
    public int TimerId { get; set; }

    public Task(string title, string description, string deadline)
    {
        Title = title;
        Description = description;
        Deadline = deadline;
    }

    public override string ToString()
    {
        var taskString = $"{Title} (Up to: {Deadline})\n" +
                         $"Description: {Description}\n" +
                         $"Status: {(IsCompleted ? "Completed" : "Is not completed")}\n" + 
                         $"Time spent: {TaskTimerManager.GetTimerStatus(TimerId)}\n" +
                         $"*************************************************************\n";
        return taskString;
    }
}