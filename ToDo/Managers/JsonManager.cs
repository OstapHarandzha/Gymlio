using System.Text.Json;
using Microsoft.VisualBasic.CompilerServices;

namespace ToDo.Managers;

public class JsonManager
{
    public void Serialize<T>(string filePath, T objectToSerialize)
    {
        var json = JsonSerializer.Serialize(objectToSerialize);
        File.WriteAllText(filePath, json);
    }

    public T? Deserialize<T>(string filePath)
    {
        var jsonToDeserialize = File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<T>(jsonToDeserialize);
    }
}