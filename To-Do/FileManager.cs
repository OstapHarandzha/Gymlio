namespace To_Do;

public class FileManager ()
{
    public void AppendTask(string filePath, string value)
    {
        File.AppendAllText(filePath, value);
    }
}