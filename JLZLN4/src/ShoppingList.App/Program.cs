using System.Text.Json;

using ShoppingList.App.Data;
using ShoppingList.App.Models;

string dataFilePath = Path.Combine(AppContext.BaseDirectory, "shopping-list.json");
ShoppingListFileReader fileReader = new();

try
{
    List<ShoppingItem> shoppingItems = fileReader.Load(dataFilePath);

    Console.WriteLine($"Betöltött tételek száma: {shoppingItems.Count}");
    foreach (ShoppingItem item in shoppingItems)
    {
        Console.WriteLine($"- {item.Name} ({item.Category}): {item.Quantity} db x {item.UnitPrice} Ft");
    }
}
catch (FileNotFoundException exception)
{
    Console.WriteLine($"Hiba: {exception.Message}");
}
catch (JsonException exception)
{
    Console.WriteLine($"Hibás JSON formátum: {exception.Message}");
}
