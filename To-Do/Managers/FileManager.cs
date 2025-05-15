namespace To_Do.Managers;

public class FileManager ()
{
    public void AppendString(string filePath, string value)
    {
        File.AppendAllText(filePath, value + Environment.NewLine);
    }

    public string ReadFile(string path)
    {
        return File.ReadAllText(path);
    }
}