# Services – Core megvalósítások

Ezek az osztályok valósítják meg az [interfészeket](../Abstractions/README.md)
és használják a [modelleket](../Models/README.md).

## Betöltés és összehasonlítás

- `JsonProblemLoader` (`JsonProblemLoader.cs`) `System.Text.Json`-nal olvassa a
  feladatot, a JSON-mezőneveknél nem különbözteti meg a kis- és nagybetűt.
  Ellenőrzi a címet, pozitív időkorlátot, nem üres és egyedi azonosítójú
  tesztlistát, a nem negatív pontokat és a túlcsordulás nélküli összpontot.
  Hiányzó bemenet/elvárt kimenet esetén `InvalidDataException`, hibás JSON
  esetén a JSON-olvasó hibája jelzi a problémát.
- `NormalizedOutputComparer` (`NormalizedOutputComparer.cs`) a `CRLF` és `CR`
  sortöréseket `LF`-re egységesíti, majd a kimenet legvégéről eltávolítja a
  whitespace-t. A belső karaktereket és szóközöket pontosan hasonlítja össze.

## Fordítás és folyamatfuttatás

- `DotnetProjectBuilder` (`DotnetProjectBuilder.cs`) `dotnet build -c Release`
  folyamatot indít legfeljebb 120 másodperces korláttal. Sikeres build után a
  `dotnet msbuild -getProperty:TargetPath` segítségével keresi meg a futtatandó
  assemblyt. Sikertelen vagy túllépett build hibás `ProjectBuildResult`-ot ad.
- `SystemProcessRunner` (`SystemProcessRunner.cs`) shell közbeiktatása nélkül
  indít folyamatot `ProcessStartInfo.ArgumentList`-tel. Aszinkron módon írja
  a standard bemenetet, olvassa a stdout/stderr csatornákat és méri az időt.
  Időtúllépéskor a teljes folyamatfát leállítja; a hívó lemondása leállítja és
  továbbadja a megszakítást.

## Értékelés

`JudgeService` (`JudgeService.cs`) először betölti a feladatot, majd `.csproj`
cél esetén lefordítja a projektet. Sikertelen fordításkor minden tesztesethez
`CompilationError` eredményt és build-részleteket ad. Egyébként minden tesztet
külön folyamatban futtat, sorrendben `TimeLimitExceeded`, `RuntimeError`,
`Accepted` vagy `WrongAnswer` verdictet állapít meg. Pont csak az elfogadott
tesztekért jár; a végén összesített `SubmissionReport` készül.

## Biztonsági megjegyzés

`SystemProcessRunner` nem sandbox: a célprogram a gazdagépen fut, és a jelenlegi
megvalósítás nem korlátozza az operációs rendszerhez való hozzáférését.
