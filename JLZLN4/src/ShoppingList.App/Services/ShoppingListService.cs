using ShoppingList.App.Models;

namespace ShoppingList.App.Services;

public sealed class ShoppingListService(List<ShoppingItem> items)
{
    public List<ShoppingItem> GetItemsToBuy()
    {
        return items
            .Where(item => !item.IsPurchased)
            .OrderBy(item => item.Name)
            .ToList();
    }

    public List<ShoppingItem> GetPurchasedItems()
    {
        return items
            .Where(item => item.IsPurchased)
            .OrderBy(item => item.Name)
            .ToList();
    }

    public Dictionary<string, decimal> GetTotalPriceByCategory()
    {
        return items
            .GroupBy(item => item.Category)
            .OrderBy(group => group.Key)
            .ToDictionary(group => group.Key, group => group.Sum(item => item.TotalPrice));
    }

    public decimal GetRemainingCost()
    {
        return items
            .Where(item => !item.IsPurchased)
            .Sum(item => item.TotalPrice);
    }

    public ShoppingItem? GetMostExpensiveItem()
    {
        return items
            .OrderByDescending(item => item.TotalPrice)
            .FirstOrDefault();
    }


    public ShoppingItem? GetCheapestItem()
    {
        return items
            .OrderBy(item => item.TotalPrice)
            .FirstOrDefault();
    }

    public void AddItem(ShoppingItem newItem)
    {
        if (items.Any(item => item.Name.Equals(newItem.Name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("Ez a tétel már szerepel a listán: " + newItem.Name);
        }

        items.Add(newItem);
    }

    public void MarkAsPurchased(string itemName)
    {
        int itemIndex = items.FindIndex(item => item.Name.Equals(itemName, StringComparison.OrdinalIgnoreCase));
        if (itemIndex < 0)
        {
            throw new InvalidOperationException($"Nincs ilyen tétel a listán: {itemName}");
        }

        items[itemIndex] = items[itemIndex] with { IsPurchased = true };
    }
}
