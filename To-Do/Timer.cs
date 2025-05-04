namespace To_Do;

public class Timer
{
    bool IsRunning { get; set; }
    DateTime StartTime { get; set; }
    TimeSpan ElapsedTime { get; set; } = TimeSpan.Zero;
    
    public void StartTimerForTask()
    {
        if (!IsRunning)
        {
            StartTime = DateTime.Now;
            IsRunning = true;
            Console.WriteLine("Timer Started");
        }
        else
        {
            Console.WriteLine("Timer is already running");
        }
    }

    public void StopTimerForTask()
    {
        if (IsRunning)
        {
            ElapsedTime += DateTime.Now - StartTime;
            IsRunning = false;
            Console.WriteLine(
                $"Timer has stopped. Elapsed time on that task is: {(int)ElapsedTime.TotalHours}h {ElapsedTime.Minutes}m {ElapsedTime.Seconds}s");
        }
        else
        {
            Console.WriteLine("Timer is not running");
        }
    }
}