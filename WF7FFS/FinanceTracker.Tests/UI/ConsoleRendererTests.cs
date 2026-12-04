using System.Globalization;

using FinanceTracker.Client;
using FinanceTracker.Core.Models;

using NUnit.Framework;

namespace FinanceTracker.Tests.UI;

[TestFixture]
public class ConsoleRendererTests
{
    private StringWriter _output = null!;
    private ConsoleRenderer _renderer = null!;

    [SetUp]
    public void SetUp()
    {
        _output = new StringWriter();
        _renderer = new ConsoleRenderer(_output, CultureInfo.InvariantCulture);
    }

    [TearDown]
    public void TearDown()
    {
        _output.Dispose();
    }

    private static List<Transaction> CreateSample()
    {
        return new List<Transaction>
        {
            Transaction.Create(new DateOnly(2026, 3, 1), 450000m, TransactionType.Income, "Fizetés", "Márciusi bér"),
            Transaction.Create(new DateOnly(2026, 3, 9), 2490m, TransactionType.Expense, "Étkezés", "Ebéd")
        };
    }

    // Formázás

    [TestCase(2490, "2,490 Ft")]
    [TestCase(0, "0 Ft")]
    [TestCase(-122490, "-122,490 Ft")]
    public void FormatMoney_WholeAmounts_HaveNoDecimals(int amount, string expected)
    {
        Assert.That(_renderer.FormatMoney(amount), Is.EqualTo(expected));
    }

    [Test]
    public void FormatMoney_FractionalAmount_ShowsTwoDecimals()
    {
        Assert.That(_renderer.FormatMoney(1234.5m), Is.EqualTo("1,234.50 Ft"));
    }

    [Test]
    public void FormatDate_UsesIsoFormat()
    {
        Assert.That(ConsoleRenderer.FormatDate(new DateOnly(2026, 3, 9)), Is.EqualTo("2026-03-09"));
    }

    [Test]
    public void FormatBrief_Null_ReturnsPlaceholder()
    {
        Assert.That(_renderer.FormatBrief(null), Is.EqualTo("nincs"));
    }

    [Test]
    public void FormatBrief_Transaction_ContainsAmountDateCategoryAndDescription()
    {
        Transaction transaction = CreateSample()[1];

        string text = _renderer.FormatBrief(transaction);

        Assert.That(text, Is.EqualTo("2,490 Ft (2026-03-09, Étkezés, Ebéd)"));
    }

    // Táblázatok

    [Test]
    public void WriteTransactionTable_Empty_WritesPlaceholderMessage()
    {
        _renderer.WriteTransactionTable(new List<Transaction>(), numbered: true);

        Assert.That(_output.ToString(), Does.Contain("Nincs megjeleníthető tranzakció."));
    }

    [Test]
    public void WriteTransactionTable_ShowsAllFieldsOfEveryRow()
    {
        _renderer.WriteTransactionTable(CreateSample(), numbered: false);
        string text = _output.ToString();

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Contain("2026-03-01"));
            Assert.That(text, Does.Contain("Bevétel"));
            Assert.That(text, Does.Contain("450,000 Ft"));
            Assert.That(text, Does.Contain("Márciusi bér"));
            Assert.That(text, Does.Contain("Kiadás"));
            Assert.That(text, Does.Contain("Étkezés"));
            Assert.That(text, Does.Contain("2,490 Ft"));
        });
    }

    [Test]
    public void WriteTransactionTable_Numbered_StartsRowsWithSequenceNumbers()
    {
        _renderer.WriteTransactionTable(CreateSample(), numbered: true);
        string[] lines = _output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Multiple(() =>
        {
            Assert.That(lines[0].TrimStart(), Does.StartWith("#"));
            Assert.That(lines[2].TrimStart(), Does.StartWith("1"));
            Assert.That(lines[3].TrimStart(), Does.StartWith("2"));
        });
    }

    [Test]
    public void WriteTransactionTable_AlignsAmountColumnToTheRight()
    {
        _renderer.WriteTransactionTable(CreateSample(), numbered: false);
        string[] lines = _output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        int firstEnd = lines[2].IndexOf("450,000 Ft", StringComparison.Ordinal) + "450,000 Ft".Length;
        int secondEnd = lines[3].IndexOf("2,490 Ft", StringComparison.Ordinal) + "2,490 Ft".Length;

        Assert.That(secondEnd, Is.EqualTo(firstEnd));
    }

    [Test]
    public void WriteCategorySummaries_ShowsCategoryTotalCountAndAverage()
    {
        List<CategorySummary> summaries = new()
        {
            new CategorySummary("Étkezés", 36000m, 3, 12000m)
        };

        _renderer.WriteCategorySummaries(summaries);
        string text = _output.ToString();

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Contain("Étkezés"));
            Assert.That(text, Does.Contain("36,000 Ft"));
            Assert.That(text, Does.Contain("12,000 Ft"));
        });
    }

    [Test]
    public void WriteMonthlySummaries_ShowsMonthAndBalance()
    {
        List<MonthlySummary> summaries = new() { new MonthlySummary(2026, 1, 450000m, 141000m) };

        _renderer.WriteMonthlySummaries(summaries);
        string text = _output.ToString();

        Assert.Multiple(() =>
        {
            Assert.That(text, Does.Contain("2026-01"));
            Assert.That(text, Does.Contain("309,000 Ft"));
        });
    }

    [Test]
    public void WriteSummaries_Empty_WriteNoDataMessage()
    {
        _renderer.WriteCategorySummaries(new List<CategorySummary>());
        _renderer.WriteMonthlySummaries(new List<MonthlySummary>());

        Assert.That(_output.ToString(), Does.Contain("Nincs adat."));
    }

    // Üzenetek

    [Test]
    public void WriteError_PrefixesTheMessage()
    {
        _renderer.WriteError("Sérült fájl.");

        Assert.That(_output.ToString(), Does.Contain("Hiba: Sérült fájl."));
    }

    [Test]
    public void WriteHeading_UnderlinesTheTitle()
    {
        _renderer.WriteHeading("Statisztikák");

        Assert.That(_output.ToString(), Does.Contain(new string('=', "Statisztikák".Length)));
    }
}
