# WFTUPQ – dokumentáció

Ez a mappa a .NET 10-es automatikus kódkiértékelő megoldás forrását tartalmazza.
Az aktív solution a `WFTUPQ.sln`; projektjei a Core könyvtár, a CLI és a tesztek.

## Mappák

- [WFTUPQ.Core](WFTUPQ.Core/README.md) – UI-független kiértékelő motor.
- [WFTUPQ.Cli](WFTUPQ.Cli/README.md) – parancssori felület és riportok.
- [WFTUPQ.Tests](WFTUPQ.Tests/README.md) – xUnit egységtesztek.
- [SampleData](SampleData/README.md) – minta feladat és beadandó program.
- [Specifications.md](Specifications.md) – a projekt követelményei és tervezett fázisai.

## Kiértékelési folyamat

1. A CLI argumentumai megadják a feladat JSON-fájlját és a célprojektet vagy
   futtatható állományt.
2. A Core betölti és ellenőrzi a feladatot; `.csproj` cél esetén előbb Release
   módban fordít.
3. Minden teszteset bemenete a beadott folyamat standard bemenetére kerül.
   A motor a kimenetet összeveti az elvárt eredménnyel, időkorlátot figyel,
   pontot számol és `SubmissionReport` objektumot készít.
4. A CLI megjeleníti az eredményt, és opcionálisan JSON-ba menti.

## Biztonsági korlát

A `SystemProcessRunner` jelenlegi változata közvetlenül a gazdagépen indít
folyamatokat. Nem nyújt biztonsági izolációt, ezért csak megbízható kóddal
használd. A Docker-alapú izoláció a specifikáció későbbi fázisa.

## Megjegyzés (AI-használat)

- A CLI parancssori kapcsolói (`CommandLineOptions.cs`) AI által lettek javasolva.
- A projekt dokumentációja (a `README.md` fájlok) AI segítségével készült.
