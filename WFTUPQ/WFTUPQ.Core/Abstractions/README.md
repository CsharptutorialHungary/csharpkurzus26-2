# Abstractions – Core interfészek

Az itt szereplő interfészek választják el a bíró folyamatát a fájlbetöltéstől,
a folyamatindítástól és a konkrét összehasonlítási módtól. A hozzájuk tartozó
alapértelmezett megvalósításokat a [Services](../Services/README.md) dokumentálja.

| Fájl / interfész | Felelősség |
|---|---|
| `IProblemLoader.cs` – `IProblemLoader` | A `LoadAsync(path, cancellationToken)` feladatleírást ad vissza aszinkron módon. |
| `IProjectBuilder.cs` – `IProjectBuilder` | A `BuildAsync(projectPath, cancellationToken)` projektet fordít, és `ProjectBuildResult`-ban adja vissza az eredményt. |
| `IProcessRunner.cs` – `IProcessRunner` | A `RunAsync` végrehajt egy programot megadott argumentumokkal, bemenettel, munkakönyvtárral és időkorláttal; eredménye a folyamatkimeneteket és az időt tartalmazza. |
| `IOutputComparer.cs` – `IOutputComparer` | Az `AreEqual(expected, actual)` eldönti, hogy a tényleges kimenet elfogadható-e. |
| `IJudgeService.cs` – `IJudgeService` | Az `EvaluateAsync(problemPath, targetPath, cancellationToken)` összefogja a teljes feladatkiértékelést és `SubmissionReport`-ot ad. |

Az aszinkron metódusok opcionális `CancellationToken` paramétere lehetővé teszi
a hívó félnek a művelet megszakítását.
