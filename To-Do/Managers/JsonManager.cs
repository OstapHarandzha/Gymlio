using System.Text.Json;
using To_Do.MainEntities;
using Microsoft.VisualBasic.CompilerServices;

namespace To_Do.Managers;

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