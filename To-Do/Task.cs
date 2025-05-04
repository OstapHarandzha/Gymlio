namespace To_Do;

public class Task
{
    int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Deadline { get; set; }
    bool IsCompleted { get; set; }
    int MinutesSpent { get; set; }

    public Task(string _title, string _description, string _deadline)
    {
        Title = _title;
        Description = _description;
        Deadline = _deadline;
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