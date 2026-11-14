using FinanceTracker.Client;
using FinanceTracker.Core.Models;

using NUnit.Framework;

namespace FinanceTracker.Tests.UI;

[TestFixture]
public class InputHelperTests
{
    private StringWriter _output = null!;

    [SetUp]
    public void SetUp()
    {
        _output = new StringWriter();
    }

    [TearDown]
    public void TearDown()
    {
        _output.Dispose();
    }

    // Szkriptelt bemenet: minden megadott string egy külön sor (üres string = Enter).
    private InputHelper CreateHelper(params string[] lines)
    {
        string text = lines.Length == 0 ? string.Empty : string.Join("\n", lines) + "\n";
        return new InputHelper(new StringReader(text), _output);
    }

    // Összeg

    [TestCase("2490", 2490)]
    [TestCase("1234,5", 1234.5)]
    [TestCase("1234.5", 1234.5)]
    [TestCase("1 234 567", 1234567)]
    [TestCase("  800  ", 800)]
    public void ReadAmount_ValidInput_ParsesBothDecimalSeparatorsAndSpaces(string text, double expected)
    {
        InputHelper helper = CreateHelper(text);

        decimal amount = helper.ReadAmount("Összeg");

        Assert.That(amount, Is.EqualTo((decimal)expected));
    }

    [Test]
    public void ReadAmount_NotANumber_ShowsErrorAndAsksAgain()
    {
        InputHelper helper = CreateHelper("abc", "1500");

        decimal amount = helper.ReadAmount("Összeg");

        Assert.Multiple(() =>
        {
            Assert.That(amount, Is.EqualTo(1500m));
            Assert.That(_output.ToString(), Does.Contain("Érvénytelen szám"));
        });
    }

    [TestCase("0")]
    [TestCase("-5")]
    public void ReadAmount_NonPositive_ShowsErrorAndAsksAgain(string text)
    {
        InputHelper helper = CreateHelper(text, "100");

        decimal amount = helper.ReadAmount("Összeg");

        Assert.Multiple(() =>
        {
            Assert.That(amount, Is.EqualTo(100m));
            Assert.That(_output.ToString(), Does.Contain("pozitívnak"));
        });
    }

    [Test]
    public void ReadAmount_BlankWithDefault_ReturnsDefault()
    {
        InputHelper helper = CreateHelper(string.Empty);

        Assert.That(helper.ReadAmount("Összeg", 2500m), Is.EqualTo(2500m));
    }

    [Test]
    public void ReadAmount_BlankWithoutDefault_AsksAgain()
    {
        InputHelper helper = CreateHelper(string.Empty, "50");

        Assert.That(helper.ReadAmount("Összeg"), Is.EqualTo(50m));
    }

    [Test]
    public void ReadAmount_ShowsDefaultInPrompt()
    {
        InputHelper helper = CreateHelper(string.Empty);

        helper.ReadAmount("Összeg", 2500m);

        Assert.That(_output.ToString(), Does.Contain("[2500]"));
    }

    // Dátum

    [TestCase("2026-03-15")]
    [TestCase("2026.03.15")]
    [TestCase("2026.03.15.")]
    [TestCase("2026. 03. 15.")]
    [TestCase("2026/3/15")]
    public void ReadDate_CommonFormats_AreAccepted(string text)
    {
        InputHelper helper = CreateHelper(text);

        Assert.That(helper.ReadDate("Dátum"), Is.EqualTo(new DateOnly(2026, 3, 15)));
    }

    [Test]
    public void ReadDate_InvalidDate_ShowsErrorAndAsksAgain()
    {
        InputHelper helper = CreateHelper("2026-13-40", "holnap", "2026-03-15");

        DateOnly date = helper.ReadDate("Dátum");

        Assert.Multiple(() =>
        {
            Assert.That(date, Is.EqualTo(new DateOnly(2026, 3, 15)));
            Assert.That(_output.ToString(), Does.Contain("Érvénytelen dátum"));
        });
    }

    [Test]
    public void ReadDate_BlankWithDefault_ReturnsDefault()
    {
        InputHelper helper = CreateHelper(string.Empty);

        Assert.That(helper.ReadDate("Dátum", new DateOnly(2026, 10, 9)), Is.EqualTo(new DateOnly(2026, 10, 9)));
    }

    // Egész szám

    [Test]
    public void ReadInt_OutOfRangeOrNotANumber_AsksAgainUntilValid()
    {
        InputHelper helper = CreateHelper("9", "x", "-1", "3");

        int value = helper.ReadInt("Választás", 0, 7);

        Assert.Multiple(() =>
        {
            Assert.That(value, Is.EqualTo(3));
            Assert.That(_output.ToString(), Does.Contain("0 és 7"));
        });
    }

    [TestCase("0", 0)]
    [TestCase("7", 7)]
    public void ReadInt_Boundaries_AreInclusive(string text, int expected)
    {
        InputHelper helper = CreateHelper(text);

        Assert.That(helper.ReadInt("Választás", 0, 7), Is.EqualTo(expected));
    }

    // Szöveg

    [Test]
    public void ReadRequiredText_BlankThenValue_AsksAgainAndTrims()
    {
        InputHelper helper = CreateHelper("   ", "  Rezsi  ");

        string text = helper.ReadRequiredText("Kategória");

        Assert.Multiple(() =>
        {
            Assert.That(text, Is.EqualTo("Rezsi"));
            Assert.That(_output.ToString(), Does.Contain("nem lehet üres"));
        });
    }

    [Test]
    public void ReadRequiredText_BlankWithDefault_KeepsDefault()
    {
        InputHelper helper = CreateHelper(string.Empty);

        Assert.That(helper.ReadRequiredText("Kategória", "Étkezés"), Is.EqualTo("Étkezés"));
    }

    [Test]
    public void ReadOptionalText_Blank_ReturnsEmptyString()
    {
        InputHelper helper = CreateHelper(string.Empty);

        Assert.That(helper.ReadOptionalText("Leírás"), Is.EqualTo(string.Empty));
    }

    [Test]
    public void ReadOptionalText_BlankWithDefault_KeepsDefault()
    {
        InputHelper helper = CreateHelper(string.Empty);

        Assert.That(helper.ReadOptionalText("Leírás", "Ebéd"), Is.EqualTo("Ebéd"));
    }

    [Test]
    public void ReadOptionalText_Dash_ClearsTheValue()
    {
        InputHelper helper = CreateHelper("-");

        Assert.That(helper.ReadOptionalText("Leírás", "Ebéd"), Is.EqualTo(string.Empty));
    }

    // Típus és igen/nem

    [TestCase("1", TransactionType.Income)]
    [TestCase("2", TransactionType.Expense)]
    public void ReadType_ValidChoice_ReturnsMatchingType(string text, TransactionType expected)
    {
        InputHelper helper = CreateHelper(text);

        Assert.That(helper.ReadType("Típus"), Is.EqualTo(expected));
    }

    [Test]
    public void ReadType_InvalidThenBlankWithDefault_ReturnsDefault()
    {
        InputHelper helper = CreateHelper("3", string.Empty);

        TransactionType type = helper.ReadType("Típus", TransactionType.Expense);

        Assert.Multiple(() =>
        {
            Assert.That(type, Is.EqualTo(TransactionType.Expense));
            Assert.That(_output.ToString(), Does.Contain("1-et (bevétel)"));
        });
    }

    [TestCase("i", true)]
    [TestCase("IGEN", true)]
    [TestCase("n", false)]
    [TestCase("Nem", false)]
    public void ReadYesNo_RecognisedAnswers_AreParsed(string text, bool expected)
    {
        InputHelper helper = CreateHelper(text);

        Assert.That(helper.ReadYesNo("Biztos?"), Is.EqualTo(expected));
    }

    [Test]
    public void ReadYesNo_UnrecognisedAnswer_AsksAgain()
    {
        InputHelper helper = CreateHelper("talán", "i");

        Assert.That(helper.ReadYesNo("Biztos?"), Is.True);
    }

    // A bemenet vége

    [Test]
    public void AnyRead_EndOfInput_ThrowsEndOfStreamException()
    {
        InputHelper helper = CreateHelper();

        Assert.Throws<EndOfStreamException>(() => helper.ReadInt("Választás", 0, 7));
    }

    [Test]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => new InputHelper(null!, new StringWriter()));
            Assert.Throws<ArgumentNullException>(() => new InputHelper(new StringReader(string.Empty), null!));
        });
    }
}
