var numbers = Console.ReadLine()?
    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
    .Select(int.Parse)
    .ToArray() ?? [];

if (numbers.Length != 2)
{
    return 1;
}

Console.WriteLine(numbers[0] + numbers[1]);
return 0;
