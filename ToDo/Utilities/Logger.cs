namespace ToDo.Utilities;

public class Logger
{
    private const string LogFilePath = "log.txt";

    public void Log(Exception e)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string logMessage = $"{timestamp} - Exception: {e.Message}\n";
        File.AppendAllText(LogFilePath, logMessage + Environment.NewLine);
    }
}