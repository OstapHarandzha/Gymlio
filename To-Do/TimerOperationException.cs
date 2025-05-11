namespace To_Do;

public class TimerOperationException(string message) : Exception
{
    public string Message { get; } = message;
}