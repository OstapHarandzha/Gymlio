using System.Text.Json;
using Microsoft.VisualBasic.CompilerServices;

namespace ToDo.Managers;

public class JsonManager
{
    public void Serialize<T>(string filePath, T objectToSerialize)
    {
        var json = JsonSerializer.Serialize(objectToSerialize);
        File.AppendAllText(filePath, json + Environment.NewLine);
    }

    public T? Deserialize<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json);
    }
}