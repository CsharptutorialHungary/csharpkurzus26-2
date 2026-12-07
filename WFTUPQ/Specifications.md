# Projekt Specifikáció – Bíró Rendszer (`WFTUPQ`)

**Tantárgy:** Alkalmazásfejlesztés C# alapokon a modern fejlesztési irányelvek bemutatásával

**Készítette:** robmosz05 (`WFTUPQ`)

**GitHub Repository:** `https://github.com/robmosz05/csharpkurzus26-2` (forkolva: `CsharptutorialHungary/csharpkurzus26-2`)

**Beadási határidő:** 2026. december 7. (Pull Request nyitása + szóbeli védés)

## 1. Projekt összefoglaló és hosszú távú vízió

* **Alkalmazás típusa:** Moduláris .NET 10 alapú automata kódkiértékelő („Bíró”) rendszer.

* **Rövid távú cél (2026. dec. 7. – Tantárgyi beadás):** Egy tiszta, rétegzett .NET 10 megoldás (`WFTUPQ.Core` + `WFTUPQ.Cli`), amely parancssorból képes feladatokat betölteni, beadott megoldásokat lefuttatni, mérni a futási időt, kezelni a hibákat, és objektív értékelést adni.

* **Hosszú távú cél (Félév utáni továbbfejlesztés – Éles használat):** A független `WFTUPQ.Core` kiértékelő motorra ráépülő **ASP.NET Core Minimal API** + **HTML/CSS/JS webes felület**, **Docker** konténeres környezetbe csomagolva (amely egyben a nem megbízható kódok biztonságos izolációját is megoldja).

* **Fő architekturális elv:** A kiértékelő motor (`WFTUPQ.Core`) **semmilyen függőséggel nem rendelkezik** sem a konzoltól, sem a webes rétegtől – tiszta C# könyvtárként működik, így bármilyen felület (CLI, Web API, desktop) alá közvetlenül beköthető.

## 2. Fejlesztői környezet és technológiai stack

* **Keretrendszer:** .NET 10.0 (`net10.0`, C# 14)

* **Megoldás helye a repóban:** `WFTUPQ/` (Solution: `WFTUPQ.slnx` vagy `WFTUPQ.sln`)

* **IDE:** Visual Studio 2026 / VS Code + C# Dev Kit

* **Verziókezelés & munkamenet:**

  * Saját fork (`robmosz05/csharpkurzus26-2`)

  * Fejlesztés saját branch-en `biro`

  * Beadás: Pull Request nyitása az eredeti repó felé legkésőbb **december 7-ig**

* **Fázisonkénti technológiák:**

  * *1–2. fázis (Beadásig):* `Microsoft.Extensions.DependencyInjection`, `System.Text.Json`, `System.Diagnostics.Process`, opcionálisan `xUnit`.

  * *3. fázis (Jövőbeli bővítés):* ASP.NET Core Minimal API, statikus HTML5 + CSS3 + Vanilla JS frontend, Dockerfile + Docker Compose.

## 3. Fejlesztési fázisok: MVP → Teljes CLI → Web UI & Docker

### 3.1. Fázis 1: MVP – Működő Core + CLI alapverzió (Cél: dec. 4-ig)

Az első mérföldkő célja egy hibátlanul forduló, végigtesztelt alaprendszer, amely teljesíti az összes alapvető bíró-követelményt:

1. **Feladat- és teszteset-betöltés (`IProblemLoader`):**

   * JSON fájlból (`problem.json`) beolvassa a feladat címét, az időkorlátot ($\text{ms}$), és a tesztesetek listáját (`Id`, `Input`, `ExpectedOutput`, `Points`).

2. **Külső folyamat futtatása (`IProcessRunner`):**

   * Képes elindítani egy megadott futtatható állományt (`.exe`) vagy `dotnet run` folyamatot.

   * Átadja a teszteset bemenetét (`StandardInput`), majd lezárja a streamet.

   * Aszinkron módon olvassa a `StandardOutput` és `StandardError` csatornákat, valamint rögzíti a futási időt és a kilépési kódot (`ExitCode`).

3. **Időkorlát és futásidejű hibák kezelése:**

   * Időtúllépés esetén (`TimeLimitMs`) leállítja a teljes folyamatfát (`Kill(entireProcessTree: true)`), és `TimeLimitExceeded` státuszt ad.

   * Nem $0$ kilépési kód esetén `RuntimeError` státuszt ad.

4. **Kimenet-összehasonlítás (`IOutputComparer`):**

   * Sortörés- (`\r\n` vs `\n`) és záró whitespace-toleráns összehasonlítás alapján dönt az `Accepted` és `WrongAnswer` státuszok között.

5. **Konzolos megjelenítés (`WFTUPQ.Cli`):**

   * Színes, strukturált tesztesetenkénti és összesített riport kiírása a konzolra.

### 3.2. Fázis 2: Teljes verzió – Tantárgyi beadásra kész állapot (Cél: dec. 5–6.)

Az MVP-re épülő bővítések, amelyek már a jövőbeli API-használatot is előkészítik:

1. **Előfordítási lépés (`IProjectBuilder` – `CompilationError` támogatás):**

   * Ha a beadott cél `.csproj` projekt, a motor először lefuttatja a `dotnet build -c Release` parancsot. Sikertelen fordítás esetén `CompilationError` eredménnyel és a fordító hibaüzenetével tér vissza, sikeres fordításnál pedig közvetlenül a lefordított binárist futtatja a teszteken.

2. **Teljes értékelési riport modell (`SubmissionReport`):**

   * Egységes, JSON-ba közvetlenül szerializálható riport objektum (`ProblemTitle`, `SubmittedAt`, `TotalPoints`, `MaxPoints`, `Percentage`, `Results`), amelyet a CLI fájlba menthet (`--output report.json`), a jövőbeli Web API pedig közvetlenül HTTP JSON válaszként adhat vissza.

3. **Kötegelt kiértékelés (Batch mode):**

   * Egy teljes könyvtárnyi beadás (pl. több hallgató megoldásának) automatikus végigértékelése és összesítése.

4. **Egységtesztek (`WFTUPQ.Tests`):**

   * `xUnit` tesztek az összehasonlító logikára, a JSON betöltésre és a timeout-kezelésre.

### 3.3. Fázis 3: Jövőbeli kiterjesztés – HTML/CSS Web UI & Docker (Félév után)

A december 7-i beadást követően a `WFTUPQ.Core` módosítása nélkül megvalósítható rétegek:

1. **Web API réteg (`WFTUPQ.Api`):**

   * ASP.NET Core Minimal API, amely regisztrálja a `WFTUPQ.Core` szolgáltatásait (`AddJudgeCore()`).

   * Végpontok: `GET /api/problems`, `POST /api/submissions` (kód vagy fájl feltöltése és kiértékelése, `SubmissionReport` JSON visszaadása).

2. **Webes felhasználói felület (`wwwroot/` – HTML5 + CSS3 + Vanilla JS):**

   * Feladat kiválasztása, forráskód vagy `.zip`/`.cs` beadása böngészőből.

   * Tesztesetenkénti eredmények, futási idők és diff nézet megjelenítése.

3. **Dockerizálás és izolált futtatás (`Dockerfile`, `docker-compose.yml`):**

   * Az API + frontend + .NET SDK egyetlen konténerbe csomagolása.

   * `IProcessRunner` bővítése egy `DockerProcessRunner` implementációval, amely minden hallgatói kódot külön, hálózat nélküli (`--network none`), memória- és CPU-korlátozott (`--memory=256m --cpus=0.5`) konténerben futtat.

## 4. Architektúra és projektstruktúra

A megoldás többprojektű felépítést követ, hogy a üzleti logika, a CLI és a jövőbeli Web API/UI teljesen elkülönüljön:

```
WFTUPQ/
├── WFTUPQ.slnx                         # Solution fájl
├── WFTUPQ.Core/                        # 100%-ban UI-független kiértékelő motor (Class Library)
│   ├── WFTUPQ.Core.csproj
│   ├── DependencyInjection.cs          # AddJudgeCore() kiterjesztő metódus (CLI és Web API is ezt hívja)
│   ├── Models/
│   │   ├── Verdict.cs                  # Enum: Accepted, WrongAnswer, TimeLimitExceeded, RuntimeError, CompilationError
│   │   ├── TestCase.cs                 # Record: Id, Input, ExpectedOutput, Points
│   │   ├── ProblemDefinition.cs        # Record: Title, TimeLimitMs, TestCases
│   │   ├── ProcessExecutionResult.cs   # Record: ExitCode, StandardOutput, StandardError, ElapsedMs, TimedOut
│   │   ├── EvaluationResult.cs         # Record: TestCaseId, Verdict, ElapsedMs, EarnedPoints, MaxPoints, Details
│   │   └── SubmissionReport.cs         # Record: ProblemTitle, EvaluatedAt, TotalPoints, MaxPoints, Results
│   ├── Abstractions/
│   │   ├── IProblemLoader.cs
│   │   ├── IProjectBuilder.cs
│   │   ├── IProcessRunner.cs
│   │   ├── IOutputComparer.cs
│   │   └── IJudgeService.cs
│   └── Services/
│       ├── JsonProblemLoader.cs
│       ├── DotnetProjectBuilder.cs
│       ├── SystemProcessRunner.cs
│       ├── NormalizedOutputComparer.cs
│       └── JudgeService.cs
├── WFTUPQ.Cli/                         # Parancssori kliens (Console App – Dec. 7-i fő belépési pont)
│   ├── WFTUPQ.Cli.csproj               # Hivatkozik a WFTUPQ.Core projektre
│   ├── Program.cs                      # DI konténer felépítése, CLI argumentumok feldolgozása
│   └── ConsoleReportPrinter.cs         # Színes konzolos táblázat és JSON export
├── WFTUPQ.Tests/                       # Egységtesztek (xUnit)
│   └── ...
├── SampleData/                         # Minta feladat és minta megoldások teszteléshez
│   ├── problem.json
│   └── SampleSolution/
└── [Fázis 3 – Később] WFTUPQ.Api/      # ASP.NET Core Minimal API + wwwroot (index.html, styles.css, app.js) + Dockerfile
```

## 5. Kulcsfontosságú C# adatmodellek és interfészek (`WFTUPQ.Core`)

### 5.1. Modellek (`WFTUPQ.Core/Models/`)

```
namespace WFTUPQ.Core.Models;

public enum Verdict
{
    Accepted,
    WrongAnswer,
    TimeLimitExceeded,
    RuntimeError,
    CompilationError
}

public sealed record TestCase(
    int Id,
    string Input,
    string ExpectedOutput,
    int Points = 1
);

public sealed record ProblemDefinition(
    string Title,
    int TimeLimitMs,
    IReadOnlyList<TestCase> TestCases
);

public sealed record ProcessExecutionResult(
    int ExitCode,
    string StandardOutput,
    string StandardError,
    long ElapsedMs,
    bool TimedOut
);

public sealed record EvaluationResult(
    int TestCaseId,
    Verdict Verdict,
    long ElapsedMs,
    int EarnedPoints,
    int MaxPoints,
    string? Details = null
);

public sealed record SubmissionReport(
    string ProblemTitle,
    DateTimeOffset EvaluatedAtUtc,
    int TotalPoints,
    int MaxPoints,
    IReadOnlyList<EvaluationResult> Results,
    string? BuildError = null
)
{
    public double Percentage => MaxPoints == 0 ? 0 : Math.Round((double)TotalPoints / MaxPoints * 100, 2);
    public bool IsFullyAccepted => BuildError is null && Results.All(r => r.Verdict == Verdict.Accepted);
}

```

### 5.2. Interfészek és DI regisztráció (`WFTUPQ.Core/`)

```
using Microsoft.Extensions.DependencyInjection;
using WFTUPQ.Core.Abstractions;
using WFTUPQ.Core.Services;

namespace WFTUPQ.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddJudgeCore(this IServiceCollection services)
    {
        services.AddSingleton<IProblemLoader, JsonProblemLoader>();
        services.AddSingleton<IProjectBuilder, DotnetProjectBuilder>();
        services.AddSingleton<IProcessRunner, SystemProcessRunner>();
        services.AddSingleton<IOutputComparer, NormalizedOutputComparer>();
        services.AddScoped<IJudgeService, JudgeService>();
        return services;
    }
}

```

*(Ez az egyetlen `services.AddJudgeCore()` hívás köti be a teljes kiértékelő motort mind a mostani `WFTUPQ.Cli` konzolalkalmazásba, mind a későbbi `WFTUPQ.Api` webszerverbe.)*

## 6. Parancssori használat (`WFTUPQ.Cli`)

```
dotnet run --project WFTUPQ/WFTUPQ.Cli -- --problem SampleData/problem.json --target SampleData/SampleSolution/SampleSolution.csproj --output report.json

```

**Kapcsolók:**

* `--problem <út>` (`-p`): A feladat leíró JSON fájl elérési útja.

* `--target <út>` (`-t`): A vizsgálandó `.csproj` projekt vagy lefordított `.exe` / `.dll` fájl elérési útja.

* `--output <út>` (`-o`, opcionális): A `SubmissionReport` mentése JSON formátumban.

## 7. Ütemterv (Dec. 1. – Dec. 7. és azon túl)

* **Dec. 1. (Kedd):** Meglévő `WFTUPQ` mappa átalakítása többprojektű struktúrára (`WFTUPQ.Core` Class Library + `WFTUPQ.Cli` Console App + Solution fájl), modellek és interfészek létrehozása.

* **Dec. 2. (Szerda):** `JsonProblemLoader`, `NormalizedOutputComparer` és a `SampleData` minta feladat elkészítése.

* **Dec. 3. (Csütörtök):** `SystemProcessRunner` aszinkron folyamatfuttató és timeout-kezelés megvalósítása.

* **Dec. 4. (Péntek – Fázis 1 MVP):** `JudgeService`, `ConsoleReportPrinter` és `Program.cs` összekötése; végigfutó tesztelés.

* **Dec. 5. (Szombat – Fázis 2 Teljes CLI):** `DotnetProjectBuilder` (`CompilationError` kezelés), `SubmissionReport` JSON export és `xUnit` egységtesztek megírása.

* **Dec. 6. (Vasárnap):** Refaktorálás, `README.md` dokumentáció (a jövőbeli Web UI + Docker architektúra bemutatásával is), felkészülés a szóbeli védésre.

* **Dec. 7. (Hétfő – Beadás):** Végleges ellenőrzés, `git push` a saját forkra, **Pull Request nyitása**.

* **Félév után (Fázis 3):** `WFTUPQ.Api` (Minimal API) + HTML/CSS frontend + `Dockerfile` elkészítése a változatlan `WFTUPQ.Core` motorra.