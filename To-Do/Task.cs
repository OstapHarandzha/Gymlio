namespace To_Do;

public class Task
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Deadline { get; set; }
    public bool IsCompleted { get; set; } = false;
    public Timer TaskTimer { get; set; } = new Timer();

    public Task(string _title, string _description, string _deadline)
    {
        Title = _title;
        Description = _description;
        Deadline = _deadline;
    }

    public void StartTimer1()
    {
        TaskTimer.StartTimerForTask();
    }

    public void StopTimer1()
    {
        TaskTimer.StopTimerForTask();
    }

    void MarkAsCompleted()
    {
    }
}