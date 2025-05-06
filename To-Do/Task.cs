namespace To_Do;

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Deadline { get; set; }
    public bool IsCompleted { get; set; } = false;
    public Timer TaskTimer { get; set; } = new Timer();

    public Task(string title, string description, string deadline)
    {
        Title = title;
        Description = description;
        Deadline = deadline;
    }

    public bool StartTimer()
    {
        return TaskTimer.StartTimerForTask();
    }

    public bool StopTimer()
    {
        return TaskTimer.StopTimerForTask();
    }
}