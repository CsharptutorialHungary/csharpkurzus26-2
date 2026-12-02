# Bevásárlólista

Egyszerű konzolos C# alkalmazás, ami JSON fájlból betölt egy bevásárlólistát, kiír róla pár összesítést, és a megvett tételt visszamenti.

## Futtatás

```bash
dotnet run --project src/ShoppingList.App
```

## Tesztek

```bash
dotnet test
```

## Felépítés

- `src/ShoppingList.App/Models/ShoppingItem.cs` – a tétel, immutable `record`
- `src/ShoppingList.App/Data/ShoppingListFileStorage.cs` – JSON betöltés és mentés (`System.Text.Json`)
- `src/ShoppingList.App/Services/ShoppingListService.cs` – lekérdezések `List<ShoppingItem>`-en LINQ-kal
- `src/ShoppingList.App/Program.cs` – konzolos kiírás, kivételkezelés
- `src/ShoppingList.App/shopping-list.json` – minta adatok
- `tests/ShoppingList.Tests` – NUnit tesztek

## Követelmények teljesítése

| Követelmény | Hol |
|---|---|
| Kivételkezelés, hibaüzenet a képernyőn | `Program.cs` (`try-catch`) |
| Szerializáció fájlból / fájlba | `ShoppingListFileStorage` (JSON) |
| Saját immutable típus | `ShoppingItem` (`record`, módosítás `with`-tel) |
| LINQ | `ShoppingListService`: `Where`, `GroupBy`, `OrderBy`, `Sum`, `FirstOrDefault` |
| Generikus kollekció | `List<ShoppingItem>`, `Dictionary<string, decimal>` |
| Unit tesztek | `tests/ShoppingList.Tests` (NUnit) |
