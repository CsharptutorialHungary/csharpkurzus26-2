using System.Text.Encodings.Web;
using System.Text.Json;

using ShoppingList.App.Models;

namespace ShoppingList.App.Data;

public sealed class ShoppingListFileStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public List<ShoppingItem> Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"A bevásárlólista fájl nem található: {filePath}");
        }

        string json = File.ReadAllText(filePath);
        List<ShoppingItem>? items = JsonSerializer.Deserialize<List<ShoppingItem>>(json, SerializerOptions);

        return items ?? new List<ShoppingItem>();
    }

    public void Save(string filePath, List<ShoppingItem> items)
    {
        string json = JsonSerializer.Serialize(items, SerializerOptions);
        File.WriteAllText(filePath, json);
    }
}
