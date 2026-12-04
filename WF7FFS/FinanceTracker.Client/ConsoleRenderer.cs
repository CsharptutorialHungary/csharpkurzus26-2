using System.Globalization;

using FinanceTracker.Core.Models;

namespace FinanceTracker.Client;

// A kiírás és formázás helye
public sealed class ConsoleRenderer
{
    private const string ColumnSeparator = "  ";

    private readonly TextWriter _output;
    private readonly CultureInfo _culture;
    private readonly bool _useColors;

    public ConsoleRenderer(TextWriter output, CultureInfo? culture = null, bool useColors = false)
    {
        ArgumentNullException.ThrowIfNull(output);
        _output = output;
        _culture = culture ?? CultureInfo.CurrentCulture;
        _useColors = useColors;
    }

    public string FormatMoney(decimal amount)
    {
        string format = amount % 1 == 0 ? "N0" : "N2";
        return $"{amount.ToString(format, _culture)} Ft";
    }

    public static string FormatDate(DateOnly date)
    {
        return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    public static string TypeLabel(TransactionType type)
    {
        return type == TransactionType.Income ? "Bevétel" : "Kiadás";
    }

    // Egysoros leírás egy tranzakcióról, null esetén "nincs".
    public string FormatBrief(Transaction? transaction)
    {
        if (transaction is null)
        {
            return "nincs";
        }

        string description = transaction.Description.Length > 0 ? $", {transaction.Description}" : string.Empty;
        return $"{FormatMoney(transaction.Amount)} ({FormatDate(transaction.Date)}, {transaction.Category}{description})";
    }

    public void WriteMessage(string text)
    {
        _output.WriteLine(text);
    }

    public void WriteSuccess(string text)
    {
        WriteColored(text, ConsoleColor.Green);
    }

    public void WriteError(string text)
    {
        WriteColored($"Hiba: {text}", ConsoleColor.Red);
    }

    public void WriteHeading(string title)
    {
        _output.WriteLine();
        _output.WriteLine(title);
        _output.WriteLine(new string('=', title.Length));
    }

    public void WriteLabeled(string label, string value)
    {
        _output.WriteLine($"{label}: {value}");
    }

    public void WriteTransactionTable(IReadOnlyList<Transaction> transactions, bool numbered)
    {
        ArgumentNullException.ThrowIfNull(transactions);

        if (transactions.Count == 0)
        {
            _output.WriteLine("Nincs megjeleníthető tranzakció.");
            return;
        }

        List<string> header = new() { "Dátum", "Típus", "Kategória", "Összeg", "Leírás" };
        List<bool> rightAligned = new() { false, false, false, true, false };
        List<string[]> rows = new();
        List<ConsoleColor?> colors = new();

        if (numbered)
        {
            header.Insert(0, "#");
            rightAligned.Insert(0, true);
        }

        for (int i = 0; i < transactions.Count; i++)
        {
            Transaction t = transactions[i];
            List<string> cells = new()
            {
                FormatDate(t.Date), TypeLabel(t.Type), t.Category, FormatMoney(t.Amount), t.Description
            };

            if (numbered)
            {
                cells.Insert(0, (i + 1).ToString(CultureInfo.InvariantCulture));
            }

            rows.Add(cells.ToArray());
            colors.Add(t.Type == TransactionType.Income ? ConsoleColor.Green : ConsoleColor.Red);
        }

        WriteTable(header, rows, rightAligned, colors);
    }

    public void WriteCategorySummaries(IReadOnlyList<CategorySummary> summaries)
    {
        ArgumentNullException.ThrowIfNull(summaries);

        if (summaries.Count == 0)
        {
            _output.WriteLine("Nincs adat.");
            return;
        }

        List<string[]> rows = summaries
            .Select(s => new[]
            {
                s.Category,
                FormatMoney(s.Total),
                s.Count.ToString(CultureInfo.InvariantCulture),
                FormatMoney(s.Average)
            })
            .ToList();

        WriteTable(
            new[] { "Kategória", "Összesen", "Db", "Átlag" },
            rows,
            new[] { false, true, true, true });
    }

    public void WriteMonthlySummaries(IReadOnlyList<MonthlySummary> summaries)
    {
        ArgumentNullException.ThrowIfNull(summaries);

        if (summaries.Count == 0)
        {
            _output.WriteLine("Nincs adat.");
            return;
        }

        List<string[]> rows = summaries
            .Select(s => new[]
            {
                $"{s.Year}-{s.Month.ToString("00", CultureInfo.InvariantCulture)}",
                FormatMoney(s.TotalIncome),
                FormatMoney(s.TotalExpense),
                FormatMoney(s.Balance)
            })
            .ToList();

        WriteTable(
            new[] { "Hónap", "Bevétel", "Kiadás", "Egyenleg" },
            rows,
            new[] { false, true, true, true });
    }

    // Az oszlopszélességeket az adatok alapján számolja
    private void WriteTable(
        IReadOnlyList<string> header,
        IReadOnlyList<string[]> rows,
        IReadOnlyList<bool> rightAligned,
        IReadOnlyList<ConsoleColor?>? rowColors = null)
    {
        int columns = header.Count;
        int[] widths = new int[columns];

        for (int c = 0; c < columns; c++)
        {
            widths[c] = Math.Max(header[c].Length, rows.Max(row => row[c].Length));
        }

        string FormatRow(IReadOnlyList<string> cells)
        {
            List<string> padded = new();
            for (int c = 0; c < columns; c++)
            {
                bool isLast = c == columns - 1;
                if (rightAligned[c])
                {
                    padded.Add(cells[c].PadLeft(widths[c]));
                }
                else
                {
                    padded.Add(isLast ? cells[c] : cells[c].PadRight(widths[c]));
                }
            }

            return string.Join(ColumnSeparator, padded).TrimEnd();
        }

        string headerLine = FormatRow(header);
        _output.WriteLine(headerLine);
        _output.WriteLine(new string('-', headerLine.Length));

        for (int r = 0; r < rows.Count; r++)
        {
            ConsoleColor? color = rowColors?[r];
            WriteColored(FormatRow(rows[r]), color);
        }
    }

    private void WriteColored(string text, ConsoleColor? color)
    {
        if (color is null || !_useColors)
        {
            _output.WriteLine(text);
            return;
        }

        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = color.Value;
        _output.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}
