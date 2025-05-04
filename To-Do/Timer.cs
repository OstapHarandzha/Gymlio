namespace To_Do;

public class Timer : TaskManager
{
    bool IsRunning { get; set; }
    DateTime StartTime { get; set; }
    TimeSpan ElapsedTime { get; set; }
    
    public void StartTimerForTask()
    {
        StartTime = DateTime.Now;
    }
    
    void GetElapsedTime()
    {
        ElapsedTime = StartTime - DateTime.Now;
    }

    void StopTimer()
    {
        
    }
}