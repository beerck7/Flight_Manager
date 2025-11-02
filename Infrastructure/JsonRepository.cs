using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public static class JsonRepository
{
    public static void SaveToJson<T>(List<T> list, string fileName)
    {
        var json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(fileName, json);
    }

    public static List<T> LoadFromJson<T>(string fileName)
    {
        if (!File.Exists(fileName)) return new List<T>();
        var json = File.ReadAllText(fileName);
        return JsonSerializer.Deserialize<List<T>>(json);
    }
}
