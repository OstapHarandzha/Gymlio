namespace To_Do;

public class Timer
{
    bool IsRunning { get; set; }
    DateTime StartTime { get; set; }
    public TimeSpan ElapsedTime { get; set; } = TimeSpan.Zero;
    
    public bool StartTimerForTask()
    {
        if (!IsRunning)
        {
            StartTime = DateTime.Now;
            IsRunning = true;
        }
        return IsRunning;
    }

    public bool StopTimerForTask()
    {
        if (IsRunning)
        {
            ElapsedTime += DateTime.Now - StartTime;
            IsRunning = false;
        }
        return IsRunning;
    }

    public override string ToString()
    {
        return $"{(int)ElapsedTime.TotalHours}h {ElapsedTime.Minutes}m {ElapsedTime.Seconds}s";
    }
}