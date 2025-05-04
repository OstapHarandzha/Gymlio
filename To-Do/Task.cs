namespace To_Do;

public class Task
{
    int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Deadline { get; set; }
    public bool IsCompleted { get; set; } = false;
    int MinutesSpent { get; set; }

    public Task(string _title, string _description, string _deadline)
    {
        Title = _title;
        Description = _description;
        Deadline = _deadline;
        
        Timer timer = new Timer();
    }

    void StartTimer()
    {
    }

    void StopTimer()
    {
    }

    void GetRemainingTime()
    {
    }

    void MarkAsCompleted()
    {
    }

}