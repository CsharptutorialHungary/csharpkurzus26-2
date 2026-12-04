using System.Globalization;

using FinanceTracker.Core.Models;

namespace FinanceTracker.Client;

// Biztonságos adatbekérés: a hibás bemenetnél érthető üzenetet ír, és újrakérdez, ahelyett hogy kivétellel leállna.

public sealed class InputHelper
{
    private static readonly string[] DateFormats =
    {
        "yyyy-M-d", "yyyy.M.d", "yyyy.M.d.", "yyyy. M. d.", "yyyy/M/d"
    };

    private readonly TextReader _input;
    private readonly TextWriter _output;

    public InputHelper(TextReader input, TextWriter output)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(output);
        _input = input;
        _output = output;
    }

    // Kötelező szöveg, üres bemenetnél újrakérdez, kivéve ha van alapérték (Enter = aktuálist megtartja).
    public string ReadRequiredText(string prompt, string? defaultValue = null)
    {
        while (true)
        {
            string text = ReadLine(prompt, defaultValue);

            if (text.Length > 0)
            {
                return text;
            }

            if (defaultValue is not null)
            {
                return defaultValue;
            }

            _output.WriteLine("Ez a mező nem lehet üres.");
        }
    }

    // Elhagyható szöveg. A "-" törli a tartalmat.
    public string ReadOptionalText(string prompt, string? defaultValue = null)
    {
        string text = ReadLine(prompt, defaultValue);

        if (text == "-")
        {
            return string.Empty;
        }

        return text.Length == 0 ? defaultValue ?? string.Empty : text;
    }

    // Pozitív összeg, a tizedesvessző és a tizedespont is elfogadott, a szóközök nem zavarják a működést.
    public decimal ReadAmount(string prompt, decimal? defaultValue = null)
    {
        string? defaultText = defaultValue?.ToString("0.##", CultureInfo.InvariantCulture);

        while (true)
        {
            string text = ReadLine(prompt, defaultText);

            if (text.Length == 0 && defaultValue is not null)
            {
                return defaultValue.Value;
            }

            if (!TryParseAmount(text, out decimal amount))
            {
                _output.WriteLine("Érvénytelen szám. Példa: 2490 vagy 1234,56");
                continue;
            }

            if (amount <= 0)
            {
                _output.WriteLine("Az összegnek pozitívnak kell lennie.");
                continue;
            }

            return amount;
        }
    }

    public int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            string text = ReadLine($"{prompt} ({min}-{max})");

            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
                && value >= min
                && value <= max)
            {
                return value;
            }

            _output.WriteLine($"Kérlek, egész számot adj meg {min} és {max} között.");
        }
    }

    // Dátum többféle megszokott formátumban (2026-10-28, 2026.10.28., 2026. 10. 28.).
    public DateOnly ReadDate(string prompt, DateOnly? defaultValue = null)
    {
        string? defaultText = defaultValue?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        while (true)
        {
            string text = ReadLine(prompt, defaultText);

            if (text.Length == 0 && defaultValue is not null)
            {
                return defaultValue.Value;
            }

            if (DateOnly.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
            {
                return date;
            }

            _output.WriteLine("Érvénytelen dátum. Példa: 2026-03-15 vagy 2026. 03. 15.");
        }
    }

    public TransactionType ReadType(string prompt, TransactionType? defaultValue = null)
    {
        string? defaultText = defaultValue switch
        {
            TransactionType.Income => "1",
            TransactionType.Expense => "2",
            _ => null
        };

        while (true)
        {
            string text = ReadLine($"{prompt} (1 = bevétel, 2 = kiadás)", defaultText);

            if (text.Length == 0 && defaultValue is not null)
            {
                return defaultValue.Value;
            }

            if (text == "1")
            {
                return TransactionType.Income;
            }

            if (text == "2")
            {
                return TransactionType.Expense;
            }

            _output.WriteLine("Kérlek, 1-et (bevétel) vagy 2-t (kiadás) adj meg.");
        }
    }

    public bool ReadYesNo(string prompt)
    {
        while (true)
        {
            string text = ReadLine($"{prompt} (i/n)").ToLowerInvariant();

            if (text is "i" or "igen" or "y" or "yes")
            {
                return true;
            }

            if (text is "n" or "nem" or "no")
            {
                return false;
            }

            _output.WriteLine("Kérlek, 'i' (igen) vagy 'n' (nem) választ adj.");
        }
    }

    private string ReadLine(string prompt, string? defaultText = null)
    {
        string suffix = defaultText is null ? string.Empty : $" [{defaultText}]";
        _output.Write($"{prompt}{suffix}: ");

        string? line = _input.ReadLine();
        if (line is null)
        {
            throw new EndOfStreamException("A bemenet véget ért.");
        }

        return line.Trim();
    }

    private static bool TryParseAmount(string text, out decimal amount)
    {
        string normalized = text
            .Replace(" ", string.Empty)
            .Replace("\u00A0", string.Empty)
            .Replace(',', '.');

        return decimal.TryParse(
            normalized,
            NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out amount);
    }
}
