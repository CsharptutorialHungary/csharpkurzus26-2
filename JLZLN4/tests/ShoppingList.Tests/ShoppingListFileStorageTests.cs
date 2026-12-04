using System.Text.Json;

using ShoppingList.App.Data;
using ShoppingList.App.Models;

namespace ShoppingList.Tests;

public class ShoppingListFileStorageTests
{
    private ShoppingListFileStorage _storage = null!;
    private string _tempFilePath = null!;

    [SetUp]
    public void SetUp()
    {
        _storage = new ShoppingListFileStorage();
        _tempFilePath = Path.Combine(Path.GetTempPath(), $"shopping-list-test-{Guid.NewGuid()}.json");
    }

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_tempFilePath))
        {
            File.Delete(_tempFilePath);
        }
    }

    [Test]
    public void Load_MissingFile_ThrowsFileNotFoundException()
    {
        Assert.Throws<FileNotFoundException>(() => _storage.Load(_tempFilePath));
    }

    [Test]
    public void Load_InvalidJson_ThrowsJsonException()
    {
        File.WriteAllText(_tempFilePath, "ez nem JSON");

        Assert.Throws<JsonException>(() => _storage.Load(_tempFilePath));
    }

    [Test]
    public void SaveThenLoad_ReturnsEqualItems()
    {
        List<ShoppingItem> originalItems = new()
        {
            new("Tej", "Tejtermék", 2, 389m, false),
            new("Kenyér", "Pékáru", 1, 699m, true)
        };

        _storage.Save(_tempFilePath, originalItems);
        List<ShoppingItem> loadedItems = _storage.Load(_tempFilePath);

        Assert.That(loadedItems, Is.EqualTo(originalItems));
    }
}
