# WFTUPQ.Core

A Core könyvtár a kiértékelés üzleti logikáját tartalmazza, konzolos vagy webes
felületre való hivatkozás nélkül. A publikus szerződéseket az
[Abstractions](Abstractions/README.md), az adatmodelleket a
[Models](Models/README.md), a megvalósításokat a [Services](Services/README.md)
mappa írja le.

## Projektbeállítások

A `WFTUPQ.Core.csproj` `net10.0` célkeretrendszert, implicit usingokat és
nullable referenciaellenőrzést engedélyez. Egyetlen külső csomagja a DI
regisztrációhoz használt
`Microsoft.Extensions.DependencyInjection.Abstractions`.

## `DependencyInjection.AddJudgeCore`

A `DependencyInjection.cs` bővítőmetódusa egy `IServiceCollection`-be regisztrálja
a teljes motort:

- Singleton: `IProblemLoader`, `IProjectBuilder`, `IProcessRunner`,
  `IOutputComparer`.
- Scoped: `IJudgeService`.

A CLI (és egy későbbi másik felület) ezt az egy regisztrációt használva kérheti
le az `IJudgeService` példányt. A Core réteg maga nem hivatkozik a CLI-re.
