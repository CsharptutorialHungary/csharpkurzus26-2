using System.Text.Json;

using ShoppingList.App.Models;

namespace ShoppingList.App.Data;

public sealed class ShoppingListFileReader
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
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
}
