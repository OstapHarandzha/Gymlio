using To_Do.Exceptions;
using To_Do.MainEntities;
using Timer = To_Do.MainEntities.Timer;

namespace To_Do.Managers;

public class TaskTimerManager
{
    private static Dictionary<int, Timer> _taskTimers = new Dictionary<int, Timer>();
    public static int TimerId = TaskRepository.TaskId;

    public static Timer CreateTimer()
    {
        var timerId = TimerId++;
        _taskTimers[timerId] = new Timer();
        return _taskTimers[timerId];
    }
    
    public static void RemoveTimer(int timerId)
    {
        _taskTimers.Remove(timerId);
    }

    public bool StartTimer(int timerId)
    {
        if (_taskTimers.TryGetValue(timerId, out var timer))
        {
            return timer.StartTimer();
        }
        return false;
    }

    public bool StopTimer(int timerId)
    {
        if (_taskTimers.TryGetValue(timerId, out var timer))
        {
            var result = timer.StopTimer();
            var tasks = TaskRepository.GetTasks();
            tasks[timerId].TimeSpent = timer.ElapsedTime;
            return result;
        }
        return false;
    }

    public static string GetTimerStatus(int timerId)
    {
        if (_taskTimers.TryGetValue(timerId, out var timer))
        {
            return timer.ToString();
        }
        throw new TimerOperationException("Timer was not found", timerId);
    }
    
} 