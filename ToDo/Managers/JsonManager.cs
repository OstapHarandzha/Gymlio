using System.Text.Json;
using ToDo.MainEntities;
using Microsoft.VisualBasic.CompilerServices;

namespace ToDo.Managers;

public class JsonManager
{
    public string Serialize(object objectToSerialize)
    {
        var json = JsonSerializer.Serialize(objectToSerialize);
        return json;
    }

    public T? Deserialize<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json);
    }
}