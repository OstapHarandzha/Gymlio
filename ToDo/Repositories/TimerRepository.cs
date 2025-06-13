using System.Collections.Concurrent;
using ToDo.Exceptions;
using Timer = ToDo.Services.Timer;

namespace ToDo.Repositories;

public class TimerRepository
{
    private readonly ConcurrentDictionary<int, Timer> _taskTimers = new();

    public Timer CreateTimer(int taskId)
    {
        Timer timer = new Timer();
        _taskTimers.TryAdd(taskId, timer);
        return timer;
    }

    public void RemoveTimer(int taskId)
    {
        if (!_taskTimers.TryRemove(taskId, out _))
        {
            throw new TimerOperationException("Timer was not found", taskId);
        }
    }

    public Timer GetTimer(int taskId)
    {
        if (_taskTimers.TryGetValue(taskId, out var timer))
        {
            return timer;
        }
        throw new TimerOperationException("Timer was not found", taskId);
    }
}