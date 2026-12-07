# SampleSolution

Ez a `net10.0`-as konzolprogram a
[minta feladat](../problem.json) demonstrációs megoldása.

## `Program.cs`

Beolvas egy sort a standard bemenetről, szóközök mentén egész számokra bontja,
és pontosan két szám esetén kiírja az összegüket a standard kimenetre. Hibás
darabszámnál 1-es kilépési kódot ad; sikeres feldolgozás után 0-val tér vissza.
Ezt a programot a bíró minden tesztesethez külön folyamatként indítja.

## `SampleSolution.csproj`

Egyszerű .NET 10 konzolprojekt, amelyet a bíró Release konfigurációban fordít.
