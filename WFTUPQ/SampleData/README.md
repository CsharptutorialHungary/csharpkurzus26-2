# SampleData

Ez a mappa a CLI és a Core kipróbálásához használt minta feladatot, valamint
egy hozzá tartozó beadott programot tartalmaz.

## `problem.json`

A `JsonProblemLoader` által beolvasott adat:

- `title`: feladat címe.
- `timeLimitMs`: egy teszteset maximális futási ideje ezredmásodpercben.
- `testCases`: tesztesetek tömbje. Minden elem `id`, `input`,
  `expectedOutput` és opcionális `points` mezőt tartalmaz; a pont alapértéke 1.

A minta a két bemeneti egész szám összegét várja; két tesztesetben összesen
10 pont szerezhető.

## `SampleSolution`

A beadott konzolprogramot és a projektfájlt a
[SampleSolution dokumentációja](SampleSolution/README.md) ismerteti.
