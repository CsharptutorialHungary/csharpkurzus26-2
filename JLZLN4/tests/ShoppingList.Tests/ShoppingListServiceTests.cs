using ShoppingList.App.Models;
using ShoppingList.App.Services;

namespace ShoppingList.Tests;

public class ShoppingListServiceTests
{
    private List<ShoppingItem> _items = null!;
    private ShoppingListService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _items = new List<ShoppingItem>
        {
            new("Tej", "Tejtermék", 2, 400m, false),
            new("Kenyér", "Pékáru", 1, 700m, true),
            new("Alma", "Gyümölcs", 5, 100m, false),
            new("Sajt", "Tejtermék", 1, 1300m, false)
        };
        _service = new ShoppingListService(_items);
    }

    [Test]
    public void GetItemsToBuy_ReturnsOnlyUnpurchasedItemsOrderedByName()
    {
        List<ShoppingItem> itemsToBuy = _service.GetItemsToBuy();

        List<string> itemNames = itemsToBuy.Select(item => item.Name).ToList();
        Assert.That(itemNames, Is.EqualTo(new[] { "Alma", "Sajt", "Tej" }));
    }

    [Test]
    public void GetTotalPriceByCategory_SumsTotalPricePerCategory()
    {
        Dictionary<string, decimal> totalByCategory = _service.GetTotalPriceByCategory();

        Assert.That(totalByCategory, Has.Count.EqualTo(3));
        Assert.That(totalByCategory["Tejtermék"], Is.EqualTo(2100m));
        Assert.That(totalByCategory["Pékáru"], Is.EqualTo(700m));
        Assert.That(totalByCategory["Gyümölcs"], Is.EqualTo(500m));
    }

    [Test]
    public void GetRemainingCost_IgnoresPurchasedItems()
    {
        decimal remainingCost = _service.GetRemainingCost();

        Assert.That(remainingCost, Is.EqualTo(2600m));
    }

    [Test]
    public void GetMostExpensiveItem_ReturnsItemWithHighestTotalPrice()
    {
        ShoppingItem? mostExpensiveItem = _service.GetMostExpensiveItem();

        Assert.That(mostExpensiveItem?.Name, Is.EqualTo("Sajt"));
    }

    [Test]
    public void GetMostExpensiveItem_EmptyList_ReturnsNull()
    {
        ShoppingListService emptyService = new(new List<ShoppingItem>());

        Assert.That(emptyService.GetMostExpensiveItem(), Is.Null);
    }

    [Test]
    public void MarkAsPurchased_ExistingItem_ReplacesItemWithPurchasedCopy()
    {
        ShoppingItem originalItem = _items[0];

        _service.MarkAsPurchased("tej");

        Assert.That(_items[0].IsPurchased, Is.True);
        Assert.That(originalItem.IsPurchased, Is.False);
        Assert.That(_service.GetRemainingCost(), Is.EqualTo(1800m));
    }

    [Test]
    public void MarkAsPurchased_UnknownItem_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => _service.MarkAsPurchased("Csoki"));
    }


    [Test]
    public void GetPurchasedItems_ReturnsOnlyPurchasedItems()
    {
        List<ShoppingItem> purchasedItems = _service.GetPurchasedItems();

        Assert.That(purchasedItems, Has.Count.EqualTo(1));
        Assert.That(purchasedItems[0].Name, Is.EqualTo("Kenyér"));
    }


    [Test]
    public void AddItem_NewItem_AddsItemToList()
    {
        ShoppingItem newItem = new("Csoki", "Édesség", 2, 500m, false);

        _service.AddItem(newItem);

        Assert.That(_items, Has.Count.EqualTo(5));
        Assert.That(_items, Does.Contain(newItem));
    }

    [Test]
    public void AddItem_ExistingName_ThrowsInvalidOperationException()
    {
        ShoppingItem duplicateItem = new("tej", "Tejtermék", 1, 400m, false);

        Assert.Throws<InvalidOperationException>(() => _service.AddItem(duplicateItem));
    }
}
