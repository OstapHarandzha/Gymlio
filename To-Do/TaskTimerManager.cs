using System;
using System.Collections.Generic;

namespace To_Do;

public class TaskTimerManager
{
    private static Dictionary<int, Timer> _taskTimers = new Dictionary<int, Timer>();
    private static int _timerId = 1;

    public static int CreateTimer()
    {
        var timerId = _timerId++;
        _taskTimers[timerId] = new Timer();
        return timerId;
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
            return timer.StopTimer();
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

    public void RemoveTimer(int timerId)
    {
        _taskTimers.Remove(timerId);
    }
} 