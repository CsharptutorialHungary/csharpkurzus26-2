# WFTUPQ.Cli

A CLI a Core motort használó .NET 10 konzolalkalmazás. A regisztrációt
`AddJudgeCore()` végzi; az alkalmazás `IJudgeService`-en keresztül indít
kiértékelést.

## Forrásfájlok

- `Program.cs`: összeállítja a DI konténert, futtat egy beadást vagy batch
  feldolgozást, megjeleníti az eredményt, opcionálisan JSON-t ment. Kilépési
  kód: 0 teljes elfogadáskor, 1 sikertelen kiértékeléskor, 2 argumentum- vagy
  működési hibánál.
- `CommandLineOptions.cs`: a `Parse` kezeli a kapcsolókat és aliasokat,
  elutasítja az ismeretlen vagy ismételt kapcsolókat, és ellenőrzi, hogy
  pontosan egy cél (`--target` vagy `--batch`) legyen.
- `ConsoleReportPrinter.cs`: tesztenkénti és összesített riportot ír ki;
  terminálon verdict szerint színez, átirányított stdout esetén sima szöveget
  használ.
- `WFTUPQ.Cli.csproj`: `net10.0` konzolprojekt; a Core projektre és a
  Microsoft DI-csomagra hivatkozik.

## Használat

```powershell
dotnet run --project WFTUPQ\WFTUPQ.Cli -- --problem WFTUPQ\SampleData\problem.json --target WFTUPQ\SampleData\SampleSolution\SampleSolution.csproj --output report.json
```

Kapcsolók: `--problem` (`-p`) feladat-JSON; `--target` (`-t`) `.csproj`,
`.dll` vagy futtatható fájl; `--output` (`-o`) JSON-célfájl; `--help` (`-h`)
használati leírás.

Batch módban a `--target` helyett `--batch <könyvtár>` használható. Minden
közvetlen gyermekmappának pontosan egy `.csproj` fájlt kell tartalmaznia.
Az output ilyenkor a beadás neve és a hozzá tartozó riport listája.

> **Megjegyzés:** A parancssori kapcsolók (`CommandLineOptions.cs`) AI által lettek javasolva, és ez a dokumentáció is AI segítségével készült.

## Biztonság

A CLI nem biztosít izolációt a beadott kódok számára. Csak megbízható
programokat futtass vele; további részletek a
[Core szolgáltatások leírásában](../WFTUPQ.Core/Services/README.md) találhatók.
