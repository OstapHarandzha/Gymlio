using System.Text.Json;
using ToDo.MainEntities;
using Microsoft.VisualBasic.CompilerServices;

namespace ToDo.Managers;

public class JsonManager
{
    public string SerializeObject(object objectToSerialize)
    {
        var json = JsonSerializer.Serialize(objectToSerialize);
        return json;
    }

    public T? DeserializeObject<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json);
    }
}