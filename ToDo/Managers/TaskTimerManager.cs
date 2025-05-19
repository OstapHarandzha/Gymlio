using ToDo.Exceptions;
using Timer = ToDo.Services.Timer;

namespace ToDo.Managers;

public class TaskTimerManager
{
    private readonly TaskRepository _taskRepository;
    private readonly Dictionary<int, Timer> _taskTimers = new();
    private int _timerId;

    public TaskTimerManager(TaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
        _timerId = _taskRepository.TaskId;
    }

    public Timer CreateTimer()
    {
        var timerId = _timerId++;
        _taskTimers[timerId] = new Timer();
        return _taskTimers[timerId];
    }
    
    public void RemoveTimer(int timerId)
    {
        if (!_taskTimers.Remove(timerId))
        {
            throw new TimerOperationException("Timer was not found", timerId);
        }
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
            var tasks = _taskRepository.GetTasks();
            tasks[timerId].TimeSpent = timer.ElapsedTime;
            return result;
        }
        return false;
    }

    public string GetTimerStatus(int timerId)
    {
        if (_taskTimers.TryGetValue(timerId, out var timer))
        {
            return timer.ToString();
        }
        throw new TimerOperationException("Timer was not found", timerId);
    }
    
} 