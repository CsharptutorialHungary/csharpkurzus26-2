namespace ShoppingList.App.Models;

public sealed record ShoppingItem(
    string Name,
    string Category,
    int Quantity,
    decimal UnitPrice,
    bool IsPurchased)
{
    public decimal TotalPrice => Quantity * UnitPrice;
}
