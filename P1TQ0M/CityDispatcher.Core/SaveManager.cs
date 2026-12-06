using System.Text.Json;
using CityDispatcher.Core.Objects;

namespace CityDispatcher.Core;

public static class SaveManager
{
    public static void Save(TransportNetwork network, string filePath)
    {
        string json = JsonSerializer.Serialize(network, JsonSerializerOptions.Web);

        File.WriteAllText(filePath, json);
    }
}