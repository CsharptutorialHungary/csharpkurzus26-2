# WFTUPQ.Tests

A projekt `net10.0`-ra célzott xUnit teszteket tartalmaz. A `JudgeCoreTests.cs`
az alábbi működéseket ellenőrzi:

- az output-összehasonlító CRLF/LF sortörés- és záró-whitespace-toleranciáját,
  valamint a tényleges tartalmi eltérések elutasítását;
- a JSON-betöltő kis-/nagybetűtől független mezőolvasását és a hibás
  időkorlát elutasítását;
- az értékelés timeout-verdictjét, az elfogadott tesztre adott pontot, és azt,
  hogy sikertelen tesztért nem jár pont.

A `StubProblemLoader`, `StubProjectBuilder` és `StubProcessRunner` tesztduplák,
így a `JudgeService` tesztje nem indít külső folyamatot.

Tesztfuttatás a `WFTUPQ` mappából:

```powershell
dotnet test WFTUPQ.sln
```
