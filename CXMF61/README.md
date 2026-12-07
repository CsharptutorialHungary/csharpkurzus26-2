# Csillagvadász eredménytábla

## A projekt összefoglalása
Konzolos C# alkalmazás (.NET 11) egy kitalált űrlövöldözős játék eredményeinek nyilvántartására.
Eredményt lehet felvinni és törölni, pályánkénti toplistát, játékos szerinti listát és statisztikát lehet nézni.
Az adatok JSON fájlban tárolódnak.

**Állapot:** minden elem kész, a program fordítható és futtatható (`dotnet run`).

## Recordok (kész)
| Típus | Tartalma |
|---|---|
| `ScoreEntry` | Egy menet eredménye: azonosító, játékos, pálya, pontszám, időpont |
| `PlayerStatistics` | Egy játékos összesítése: menetek száma, legjobb és átlagos pontszám |

## Interfészek (kész)
### `IScoreRepository`: tárolás
- `LoadScores()`: betölti az eredményeket; ha nincs mentés, üres listát ad
- `SaveScores(scores)`: elmenti az eredményeket; igazat ad, ha sikerült

### `IScoreboardService`: műveletek
- `AddScore(playerName, levelName, score)`: új eredmény felvitele; igazat ad, ha sikerült
- `RemoveScore(scoreId)`: törlés; hamis, ha nincs ilyen eredmény vagy a mentés nem sikerült
- `GetTopScores(levelName, maximumCount)`: egy pálya toplistája
- `GetScoresByPlayer(playerName)`: egy játékos eredményei
- `GetPlayerStatistics()`: statisztika játékosonként

### `IUserInterface`: be- és kimenet
- `ReadText(prompt)`: szöveg bekérése
- `ReadNumber(prompt)`: egész szám bekérése
- `ShowMessage(message)`: üzenet kiírása
- `ShowError(errorMessage)`: hibaüzenet kiírása

## Osztályok (kész)
### `JsonScoreRepository` (`IScoreRepository`)
Konstruktor: fájlútvonal és `IUserInterface` (a hibák kiírásához).
- `LoadScores()`: ha a fájl nem létezik, üres listát ad. Egyébként `System.Text.Json`-nal beolvassa. Sérült JSON (`JsonException`), olvasási hiba (`IOException`) vagy jogosultsághiány (`UnauthorizedAccessException`) esetén hibaüzenetet ír ki, és üres listát ad. Sérült JSON esetén a fájlról `.bak` másolatot készít, hogy a következő mentés ne írja felül.
- `SaveScores(scores)`: tagolt JSON-ként fájlba írja az eredményeket. Igazat ad, ha a mentés sikerült; írási hiba esetén hibaüzenetet ír ki, és hamisat ad.

### `ScoreboardService` (`IScoreboardService`)
Konstruktor: `IScoreRepository`. Induláskor betölti az eredményeket egy `List<ScoreEntry>` listába, módosításkor azonnal ment.
- `AddScore(playerName, levelName, score)`: ellenőrzi a bemenetet (üres név vagy negatív pont esetén `ArgumentException`), létrehoz egy új `ScoreEntry`-t, hozzáadja a listához és menti; igazat ad, ha a mentés sikerült
- `RemoveScore(scoreId)`: `FirstOrDefault` (LINQ) keresi az eredményt, törli és menti; hamis, ha nincs ilyen eredmény vagy a mentés nem sikerült
- `GetTopScores(levelName, maximumCount)`: `Where` (pálya szerint) + `OrderByDescending` (pont szerint) + `Take`
- `GetScoresByPlayer(playerName)`: `Where` (játékos szerint) + `OrderByDescending` (legfrissebb elöl)
- `GetPlayerStatistics()`: `GroupBy` (játékosonként) + `Count`, `Max`, `Average` + `OrderByDescending` (legjobb pont szerint)

A névösszehasonlítás kis- és nagybetűre nem érzékeny.

### `ConsoleUserInterface` (`IUserInterface`)
- `ReadText(prompt)`: kiírja a kérdést, és beolvas egy sort (üres szöveget ad, ha nincs bemenet)
- `ReadNumber(prompt)`: addig kérdez újra, amíg egész számot kap (`int.TryParse`), hibás bevitelnél hibaüzenetet ír ki
- `ShowMessage(message)`: üzenet kiírása
- `ShowError(errorMessage)`: piros, „Hiba:” előtagú üzenet kiírása

### `ScoreboardMenu`
Konstruktor: `IScoreboardService` és `IUserInterface`.
- `Run()`: a menü főciklusa, addig fut, amíg a felhasználó a 0-t nem választja
- Privát függvények menüpontonként: `AddScore` (elkapja az `ArgumentException`-t), `ShowTopScores` (top 10 egy pályán), `ShowPlayerScores`, `ShowPlayerStatistics`, `RemoveScore` (a játékos eredményeit sorszámmal listázza, sorszám alapján töröl)
- `ShowMenuOptions` és `ShowScoreList`: a menü és a számozott eredménylista kiírása

### `Program.cs`
Top-level statements, osztály nélkül. Létrehozza és összekötve átadja az objektumokat (függőséginjektálás kézzel): `ConsoleUserInterface` → `JsonScoreRepository` (`scores.json`) → `ScoreboardService` → `ScoreboardMenu`, majd elindítja a menüt. A konzol kimenetét UTF-8-ra állítja az ékezetes betűk miatt.

## Futtatás
```
dotnet run
```
Az eredmények a `scores.json` fájlba kerülnek, ami az első mentéskor jön létre.

U.I.: A README és a gitignore-hoz használtam mesterséges inteligencia segítségét.
