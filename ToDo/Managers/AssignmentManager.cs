using ToDo.Entities;
using ToDo.Repositories;

namespace ToDo.Managers;

public class AssignmentManager
{
    private readonly JsonManager _jsonManager;
    private readonly AssignmentRepository _assignmentRepository;
    private readonly TimerRepository _timerRepository;
    private const string FilePath = "Assignments.json";
    private readonly object _locker = new();

    public AssignmentManager(JsonManager jsonManager, AssignmentRepository assignmentRepository, TimerRepository timerRepository)
    {
        _jsonManager = jsonManager;
        _assignmentRepository = assignmentRepository;
        _timerRepository = timerRepository;
    }

    public void AddAssignment(string title, string description, string deadline)
    {
        var assignment = new Assignment(title, description, deadline);
        lock (_locker)
        {
            var assignmentId = _assignmentRepository.AddAssignment(assignment);
            _timerRepository.CreateTimer(assignmentId);
        }
    }
    
    private void AddAssignment(string title, string description, string deadline, bool isCompleted, TimeSpan timeSpent)
    {
        var assignment = new Assignment(title, description, deadline, isCompleted, timeSpent);
        lock (_locker)
        {
            var assignmentId = _assignmentRepository.AddAssignment(assignment);
            var timer = _timerRepository.CreateTimer(assignmentId);
            timer.ElapsedTime = timeSpent;
        }
    }

    public void RemoveAssignment(int choice)
    {
        lock (_locker)
        {
            var assignments = _assignmentRepository.GetAssignments();
            if (assignments.TryGetValue(choice, out var assignmentToRemove))
            {
                _timerRepository.RemoveTimer(assignmentToRemove.Id);
                _assignmentRepository.RemoveAssignment(assignmentToRemove);
            }
        }
    }

    public void MarkTaskAsCompleted(int choice)
    {
        var assignments = _assignmentRepository.GetAssignments();
        var selectedAssignment = assignments[choice];
        lock (_locker)
        {
            selectedAssignment.IsCompleted = true;
        }
    }

    public void SaveAssignments()
    {
        var assignments = _assignmentRepository.GetAssignments();
        lock (_locker)
        {
            _jsonManager.Serialize(FilePath, assignments.Values);
        }
    }

    public void LoadAssignments()
    {
        var newAssignments = _jsonManager.Deserialize<List<Assignment>>(FilePath);
        
        foreach (var assignment in newAssignments!)
        {
            AddAssignment(assignment.Title, assignment.Description, assignment.Deadline, assignment.IsCompleted, assignment.TimeSpent);
        }
    }
    
    public bool StartTimer(int assignmentId)
    {
        var timer = _timerRepository.GetTimer(assignmentId);
        lock (_locker)
        {
            return timer.StartTimer();
        }
    }
    
    public bool StopTimer(int assignmentId)
    {
        var timer = _timerRepository.GetTimer(assignmentId);
        var assignments = _assignmentRepository.GetAssignments();
        lock (_locker)
        {
            var result = timer.StopTimer();
            assignments[assignmentId].TimeSpent = timer.ElapsedTime;
            return result;
        }
    }

    public async Task RunSimulationAsync()
    {
        const int amountToAdd = 10;
        var tasksToAdd = new List<Task>();
        for (int i = 0; i < amountToAdd; i++)
        {
            await Task.Delay(500);
            tasksToAdd.Add(Task.Run(() => AddAssignment($"Title", $"", $"")));
        }
        await Task.WhenAll(tasksToAdd);

        const int amountToStartTimer = 3;
        var keysToStartTimer = _assignmentRepository.GetAssignments().Keys.TakeLast(amountToStartTimer).ToList();
        var tasksToStartTimer = new List<Task>();
        foreach (var key in keysToStartTimer)
        {
            tasksToStartTimer.Add(Task.Run(() => StartTimer(key)));
        }
        await Task.WhenAll(tasksToStartTimer);

        const int amountToRemove = 5;
        var keysToRemove = _assignmentRepository.GetAssignments().Keys.Take(amountToRemove).ToList();
        var tasksToRemove = new List<Task>();
        foreach (var key in keysToRemove)
        {
            tasksToRemove.Add(Task.Run(() => RemoveAssignment(key)));
        }
        await Task.WhenAll(tasksToRemove);
        Console.WriteLine("Simulation finished");
    }
}



