using ToDo.Entities;
using ToDo.Repositories;
using System.Threading;

namespace ToDo.Managers;

public class AssignmentManager
{
    private readonly JsonManager _jsonManager;
    private readonly AssignmentRepository _assignmentRepository;
    private readonly TimerRepository _timerRepository;
    private const string FilePath = "Assignments.json";

    public AssignmentManager(JsonManager jsonManager, AssignmentRepository assignmentRepository, TimerRepository timerRepository)
    {
        _jsonManager = jsonManager;
        _assignmentRepository = assignmentRepository;
        _timerRepository = timerRepository;
    }

    public void AddAssignment(string title, string description, string deadline)
    {
        var assignment = new Assignment(title, description, deadline);
        var assignmentId = _assignmentRepository.AddAssignment(assignment);
        _timerRepository.CreateTimer(assignmentId);
    }
    
    private void AddAssignment(string title, string description, string deadline, bool isCompleted, TimeSpan timeSpent)
    {
        var assignment = new Assignment(title, description, deadline, isCompleted, timeSpent);
        var assignmentId = _assignmentRepository.AddAssignment(assignment);
        var timer = _timerRepository.CreateTimer(assignmentId);
        timer.ElapsedTime = timeSpent;
    }

    public void RemoveAssignment(int choice)
    {
        var assignments = _assignmentRepository.GetAssignments();
        _timerRepository.RemoveTimer(assignments[choice].Id);
        _assignmentRepository.RemoveAssignment(assignments[choice]);
    }

    public void MarkTaskAsCompleted(int choice)
    {
        var assignments = _assignmentRepository.GetAssignments();
        var selectedAssignment = assignments[choice];
        selectedAssignment.IsCompleted = true;
    }

    public void SaveAssignments()
    {
        var assignments = _assignmentRepository.GetAssignments();
        _jsonManager.Serialize(FilePath, assignments.Values);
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
        return timer.StartTimer();
    }
    
    public bool StopTimer(int assignmentId)
    {
        var timer = _timerRepository.GetTimer(assignmentId);
        var result = timer.StopTimer();
        var assignments = _assignmentRepository.GetAssignments();
        assignments[assignmentId].TimeSpent = timer.ElapsedTime;
        return result;
    }

    public void MultiThreadingSimulation()
    {
        for (int i = 0; i < 20; i++)
        {
            Thread newThread = new(() => AddAssignment($"Title", $"", $""));
            newThread.Start();
        }

        for (int i = 20; i > 1; i--)
        {
            Thread newThread = new(() => RemoveAssignment(i));
            newThread.Start();
        }
    }
}











