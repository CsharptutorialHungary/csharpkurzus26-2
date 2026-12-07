var line = Console.ReadLine();
if (string.IsNullOrWhiteSpace(line))
{
    return 1;
}

var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
var a = int.Parse(parts[0]);
var b = int.Parse(parts[1]);

// Szándékosan hibás: negatív szám esetén kivonás helyett abszolút értékkel számol.
Console.WriteLine(Math.Abs(a) + Math.Abs(b));
return 0;
