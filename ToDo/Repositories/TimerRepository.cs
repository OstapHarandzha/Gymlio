using ToDo.Exceptions;
using Timer = ToDo.Services.Timer;

namespace ToDo.Repositories;

public class TimerRepository
{
    private readonly Dictionary<int, Timer> _taskTimers = new();

    public Timer CreateTimer(int taskId)
    {
        Timer timer = new Timer();
        _taskTimers.Add(taskId, timer);
        return timer;
    }

    public void RemoveTimer(int taskId)
    {
        if (!_taskTimers.Remove(taskId))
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