using System.Collections.Concurrent;
using ToDo.Entities;

namespace ToDo.Repositories;

public class AssignmentRepository
{
    private readonly ConcurrentDictionary<int, Assignment> _assignments = new();
    private int _assignmentId = 1;

    public int AddAssignment(Assignment assignment)
    {
        var assignmentId = _assignmentId++;
        assignment.Id = assignmentId;
        _assignments.TryAdd(assignmentId, assignment);
        return assignmentId;
    }

    public void RemoveAssignment(Assignment assignment)
    {
        _assignments.TryRemove(assignment.Id, out _);
    }

    public ConcurrentDictionary<int, Assignment> GetAssignments()
    {
        return _assignments;
    }
}