# Models – kiértékelési adatmodellek

Az itt található `WFTUPQ.Core.Models` típusok hordozzák a feladat, a
folyamatfuttatás és az értékelés adatait. A rekordok az adatokhoz tartozó
értékjellegű C# típusok.

| Típus | Mezők és jelentés |
|---|---|
| `Verdict` | Eseteredmény: `Accepted`, `WrongAnswer`, `TimeLimitExceeded`, `RuntimeError` vagy `CompilationError`. |
| `TestCase` | `Id`: tesztazonosító; `Input`: standard bemenet; `ExpectedOutput`: elvárt kimenet; `Points`: maximálisan adható pont, alapértéke 1. |
| `ProblemDefinition` | `Title`: feladat címe; `TimeLimitMs`: tesztesetenkénti időkorlát; `TestCases`: tesztesetek listája. |
| `ProcessExecutionResult` | Kilépési kód, standard kimenet és hiba, eltelt ezredmásodpercek, valamint az időtúllépést jelző `TimedOut`. |
| `ProjectBuildResult` | `Succeeded`: sikeres-e a fordítás; `TargetPath`: elkészült futtatható assembly; standard build-kimenet és hiba. |
| `EvaluationResult` | Tesztazonosító, verdict, futási idő, szerzett és maximális pont, opcionális magyarázat (`Details`). |
| `SubmissionReport` | Feladatcím, UTC értékelési idő, összpontszám, maximális pont, tesztenkénti eredmények és opcionális `BuildError`. |

A `SubmissionReport.Percentage` két tizedesre kerekített százalékos eredmény;
nulla maximális pontnál 0. Az `IsFullyAccepted` akkor igaz, ha nincs
fordítási hiba és minden teszteredmény `Accepted`.
