using CXMF61.Interfaces;

namespace CXMF61.UI;

public class ConsoleUserInterface : IUserInterface
{
    public string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public int ReadNumber(string prompt)
    {
        while (true)
        {
            string input = ReadText(prompt);

            if (int.TryParse(input, out int number))
            {
                return number;
            }

            ShowError("Kérlek, egész számot adj meg.");
        }
    }

    public void ShowMessage(string message)
    {
        Console.WriteLine(message);
    }

    public void ShowError(string errorMessage)
    {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Hiba: {errorMessage}");
        Console.ForegroundColor = originalColor;
    }
}
