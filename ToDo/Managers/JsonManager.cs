using System.Text.Json;
using ToDo.Utilities;

namespace ToDo.Managers;

public class JsonManager
{
    private readonly Logger _logger;
    
    public JsonManager(Logger logger)
    {
        _logger = logger;
    }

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
            _logger.Log(e);
            throw;
        }
    }
}