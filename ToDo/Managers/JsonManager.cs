using System.Text.Json;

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
        try
        {
            var jsonToDeserialize = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<T>(jsonToDeserialize);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}