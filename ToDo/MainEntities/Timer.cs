namespace To_Do.MainEntities;

public class Timer
{
    bool IsRunning { get; set; }
    DateTime StartTime { get; set; }
    public TimeSpan ElapsedTime { get; set; } = TimeSpan.Zero;
    
    public bool StartTimer()
    {
        if (IsRunning)
        {
            return false;
        }
        StartTime = DateTime.Now;
        IsRunning = true;
        return true;
    }

    public bool StopTimer()
    {
        if (IsRunning)
        {
            ElapsedTime += DateTime.Now - StartTime;
            IsRunning = false;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return $"{(int)ElapsedTime.TotalHours}h {ElapsedTime.Minutes}m {ElapsedTime.Seconds}s";
    }
}