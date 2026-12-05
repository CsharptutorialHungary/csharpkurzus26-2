using System.Text.Json;

using ShoppingList.App.Data;
using ShoppingList.App.Models;
using ShoppingList.App.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

string dataFilePath = Path.Combine(AppContext.BaseDirectory, "shopping-list.json");
ShoppingListFileStorage fileStorage = new();

try
{
    List<ShoppingItem> shoppingItems = fileStorage.Load(dataFilePath);
    ShoppingListService shoppingListService = new(shoppingItems);

    Console.WriteLine($"Betöltött tételek száma: {shoppingItems.Count}");

    Console.WriteLine();
    Console.WriteLine("Még megveendő tételek:");

    int itemNumber = 1;
    
    foreach (ShoppingItem item in shoppingListService.GetItemsToBuy())
    {
        Console.WriteLine(itemNumber + ". " + item.Name + ": " + item.Quantity + " db x " + item.UnitPrice + " Ft = " + item.TotalPrice + " Ft");        
        itemNumber++;
    }

    Console.WriteLine();
    Console.WriteLine("Összeg kategóriánként:");
    
    foreach (KeyValuePair<string, decimal> categoryTotal in shoppingListService.GetTotalPriceByCategory())
    {
        Console.WriteLine($"- {categoryTotal.Key}: {categoryTotal.Value} Ft");
    }

    ShoppingItem? mostExpensiveItem = shoppingListService.GetMostExpensiveItem();
    if (mostExpensiveItem is not null)
    {
        Console.WriteLine();
        Console.WriteLine($"Legdrágább tétel: {mostExpensiveItem.Name} ({mostExpensiveItem.TotalPrice} Ft)");
    }

    Console.WriteLine($"Hátralévő költség: {shoppingListService.GetRemainingCost()} Ft");

    Console.WriteLine();
    Console.Write("Melyik tételt vetted meg? (üresen hagyva kilép): ");
    string? purchasedItemName = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(purchasedItemName))
    {
        shoppingListService.MarkAsPurchased(purchasedItemName.Trim());
        fileStorage.Save(dataFilePath, shoppingItems);
        Console.WriteLine($"Mentve. Hátralévő költség: {shoppingListService.GetRemainingCost()} Ft");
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
catch (InvalidOperationException exception)
{
    Console.WriteLine($"Hiba: {exception.Message}");
}
catch (IOException exception)
{
    Console.WriteLine($"Nem sikerült a fájl mentése: {exception.Message}");
}
