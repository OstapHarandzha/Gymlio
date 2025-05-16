using ToDo.Exceptions;
using ToDo.MainEntities;
using MainEntities_Timer = ToDo.MainEntities.Timer;
using Timer = ToDo.MainEntities.Timer;

namespace ToDo.Managers;

public class TaskTimerManager
{
    private static Dictionary<int, MainEntities_Timer> _taskTimers = new Dictionary<int, MainEntities_Timer>();
    private static int _timerId = TaskRepository.TaskId;

    public static MainEntities_Timer CreateTimer()
    {
        var timerId = _timerId++;
        _taskTimers[timerId] = new MainEntities_Timer();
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