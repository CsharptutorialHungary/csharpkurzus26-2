var line = Console.ReadLine();
if (string.IsNullOrWhiteSpace(line))
{
    return 1;
}

var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
var a = int.Parse(parts[0]);
var b = int.Parse(parts[1]);

if (a < 0 || b < 0)
{
    throw new InvalidOperationException("Negative numbers are not supported.");
}

Console.WriteLine(a + b);
return 0;
