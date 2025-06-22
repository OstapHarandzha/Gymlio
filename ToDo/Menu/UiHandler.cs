using ToDo.Exceptions;
using ToDo.Managers;
using ToDo.Repositories;
using ToDo.Utilities;

namespace ToDo.Menu;

public class UiHandler
{
    private readonly InputReader _inputReader = new();
    private readonly AssignmentRepository _assignmentRepository;
    private readonly AssignmentManager _assignmentManager;

    public UiHandler()
    {
        var logger = new Logger();
        var jsonManager = new JsonManager(logger);
        _assignmentRepository = new AssignmentRepository();
        var timerRepository = new TimerRepository();
        _assignmentManager = new AssignmentManager(jsonManager, _assignmentRepository, timerRepository);
        
    }

    public void AddAssignment()
    {
        Console.WriteLine("Title:");
        var title = _inputReader.ReadStringInput();
        
        Console.WriteLine("Description:");
        var description = _inputReader.ReadStringInput();
        
        Console.WriteLine("Deadline in format dd.mm.yyyy: (! for today's date)");
        var deadline = _inputReader.ReadStringInput();
        if (deadline == "!") { deadline = DateTime.Now.ToString("dd.MM.yyyy"); }
        
        _assignmentManager.AddAssignment(title, description, deadline);
        Console.WriteLine("Assignment added successfully!");
    }

    public void DeleteAssignment()
    {
        while (true)
        {
            if (!DisplayAssignments()) return;
            var assignments = _assignmentRepository.GetAssignments();
            Console.WriteLine("Choose the assignment id (or 0 to return): ");
            var choice = _inputReader.ReadTaskIdInput(assignments);
            if (choice == 0) return;
            
            _assignmentManager.RemoveAssignment(choice);
            Console.WriteLine("Assignment deleted successfully!");
            break;
        }
    }

    public bool DisplayAssignments()
    {
        var assignments = _assignmentRepository.GetAssignments();
        if (assignments.Count == 0)
        {
            Console.WriteLine("No assignments found");
            return false;
        }

        var iterator = 1;
        foreach (var assignment in assignments.Values)
        {
            try
            {
                Console.WriteLine($"{iterator}. {assignment}");
                iterator++;
            }
            catch (TimerOperationException e)
            {
                Console.WriteLine(e.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        return true;
        
    }
    
    public void MarkTaskAsCompleted()
    {
        while (true)
        {
            if (!DisplayAssignments()) return;
            var assignments = _assignmentRepository.GetAssignments();
            Console.WriteLine("Choose the assignment id (or 0 to return): ");
            var choice = _inputReader.ReadTaskIdInput(assignments);
            if (choice == 0) return;
            
            _assignmentManager.MarkTaskAsCompleted(choice);
            Console.WriteLine("Assignment marked as completed successfully");
            break;
        }
    }

    public void StartTimer()
    {
        while (true)
        {
            if (!DisplayAssignments()) return;
            var assignments = _assignmentRepository.GetAssignments();
            Console.WriteLine("Choose the assignment id (or 0 to return): ");
            var choice = _inputReader.ReadTaskIdInput(assignments);
            if (choice == 0) return;
            
            var selectedAssignment = assignments[choice];

            Console.WriteLine(_assignmentManager.StartTimer(selectedAssignment.Id) ? "Timer started successfully" : "Timer is already running");
            break;
        }
    }
    
    public void StopTimer()
    {
        while (true)
        {
            if (!DisplayAssignments()) return;
            var assignments = _assignmentRepository.GetAssignments();
            Console.WriteLine("Choose the assignment id (or 0 to return): ");
            var choice = _inputReader.ReadTaskIdInput(assignments);
            if (choice == 0) return;
            
            var selectedAssignment = assignments[choice];
            
            Console.WriteLine(_assignmentManager.StopTimer(selectedAssignment.Id) ? "Timer stopped successfully" : "Timer ain't running");
            break;
        }
    }

    public void SaveAssignments()
    {
        _assignmentManager.SaveAssignments();
        Console.WriteLine("All assignments saved successfully");
    }
    
    public void LoadAssignments()
    {
        _assignmentManager.LoadAssignments();
        Console.WriteLine("All assignment loaded successfully");
    }

    public async Task RunSimulationAsync()
    {
        await _assignmentManager.RunSimulationAsync();
    }
}


