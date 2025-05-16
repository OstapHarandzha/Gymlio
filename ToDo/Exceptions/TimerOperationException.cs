namespace To_Do.Exceptions;

public class TimerOperationException(string message, int timerId) : Exception
{
    public DateTime ErrorTimeStamp { get; } = DateTime.Now;

    public override string ToString()
    {
        return $"Timer Error: {message}\n" +
               $"Timer ID: {timerId}\n" +
               $"Time: {ErrorTimeStamp}\n";
    }
}