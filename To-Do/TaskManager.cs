namespace To_Do;

public class TaskManager
{
    public void AddTask(string title, string description, string deadline)
    {
        var task = new Task(title, description, deadline);
        task.TimerId = TaskTimerManager.CreateTimer();
        TaskRepository.AddTask(task);
    }

    public void DeleteTask(int choice)
    {
        var tasks = TaskRepository.GetTasks();
        TaskRepository.RemoveTask(tasks[choice - 1]);
    }

    public void MarkTaskAsCompleted(int choice)
    {
        var tasks = TaskRepository.GetTasks();
        var selectedTask = tasks[choice - 1];
        selectedTask.IsCompleted = true;
    }
}