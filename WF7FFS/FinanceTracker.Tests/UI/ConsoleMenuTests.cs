using System.Globalization;

using FinanceTracker.Client;
using FinanceTracker.Core.Exceptions;
using FinanceTracker.Core.Models;
using FinanceTracker.Core.Services;
using FinanceTracker.Tests.Stubs;

using NUnit.Framework;

namespace FinanceTracker.Tests.UI;

//  A menü teljes működése szkriptelt bemenettel, stub repositoryval.
//  Az inputok sorrendje követi a program kérdéseit.
[TestFixture]
public class ConsoleMenuTests
{
    private InMemoryTransactionRepository _repository = null!;
    private TransactionService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = new InMemoryTransactionRepository();
        _service = new TransactionService(_repository);
    }

    private async Task<string> RunSessionAsync(params string[] lines)
    {
        string text = lines.Length == 0 ? string.Empty : string.Join("\n", lines) + "\n";
        StringWriter writer = new();
        InputHelper input = new(new StringReader(text), writer);
        ConsoleRenderer renderer = new(writer, CultureInfo.InvariantCulture);
        ConsoleMenu menu = new(_service, input, renderer);

        await menu.RunAsync();

        return writer.ToString();
    }

    private static Transaction CreateMarchExpense()
    {
        return Transaction.Create(new DateOnly(2026, 3, 10), 1000m, TransactionType.Expense, "Étkezés", "Márciusi tétel");
    }

    // Indulás és kilépés

    [Test]
    public async Task Run_ShowsLoadedCountAndMenu()
    {
        _repository.Stored.Add(CreateMarchExpense());

        string output = await RunSessionAsync("0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("1 tranzakció betöltve."));
            Assert.That(output, Does.Contain("1. Új tranzakció felvétele"));
            Assert.That(_repository.LoadCallCount, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task Exit_WithoutChanges_DoesNotAskToSave()
    {
        string output = await RunSessionAsync("0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Not.Contain("kilépés előtt"));
            Assert.That(_repository.SaveCallCount, Is.EqualTo(0));
        });
    }

    [Test]
    public async Task Exit_WithUnsavedChanges_AnsweringYesSavesFirst()
    {
        await RunSessionAsync("1", "2026-03-15", "2", "2490", "Étkezés", "Ebéd", "0", "i");

        Assert.Multiple(() =>
        {
            Assert.That(_repository.SaveCallCount, Is.EqualTo(1));
            Assert.That(_repository.Stored, Has.Count.EqualTo(1));
        });
    }

    [Test]
    public async Task Exit_WithUnsavedChanges_AnsweringNoDiscardsThem()
    {
        await RunSessionAsync("1", "2026-03-15", "2", "2490", "Étkezés", "", "0", "n");

        Assert.Multiple(() =>
        {
            Assert.That(_repository.SaveCallCount, Is.EqualTo(0));
            Assert.That(_repository.Stored, Is.Empty);
        });
    }

    [Test]
    public async Task EndOfInput_ExitsGracefully()
    {
        string output = await RunSessionAsync();

        Assert.That(output, Does.Contain("véget ért"));
    }

    [Test]
    public async Task InvalidMenuChoice_ShowsHintAndAsksAgain()
    {
        string output = await RunSessionAsync("9", "0");

        Assert.That(output, Does.Contain("0 és 7"));
    }

    // Betöltési hiba

    [Test]
    public async Task LoadFails_AnsweringNo_ShowsErrorAndNeverShowsMenu()
    {
        _repository.LoadException = new DataAccessException("Sérült fájl.");

        string output = await RunSessionAsync("n");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Hiba: Sérült fájl."));
            Assert.That(output, Does.Not.Contain("Új tranzakció felvétele"));
        });
    }

    [Test]
    public async Task LoadFails_AnsweringYes_ContinuesWithEmptyData()
    {
        _repository.LoadException = new DataAccessException("Sérült fájl.");

        string output = await RunSessionAsync("i", "0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Új tranzakció felvétele"));
            Assert.That(_service.Transactions, Is.Empty);
        });
    }

    // Felvétel

    [Test]
    public async Task Add_ValidInput_StoresTransactionWithTheGivenValues()
    {
        await RunSessionAsync("1", "2026-03-15", "2", "2490", "Étkezés", "Ebéd", "0", "n");

        Transaction stored = _service.Transactions.Single();
        Assert.Multiple(() =>
        {
            Assert.That(stored.Date, Is.EqualTo(new DateOnly(2026, 3, 15)));
            Assert.That(stored.Type, Is.EqualTo(TransactionType.Expense));
            Assert.That(stored.Amount, Is.EqualTo(2490m));
            Assert.That(stored.Category, Is.EqualTo("Étkezés"));
            Assert.That(stored.Description, Is.EqualTo("Ebéd"));
        });
    }

    [Test]
    public async Task Add_InvalidEntries_AreRepromptedWithoutLosingTheRest()
    {
        string output = await RunSessionAsync(
            "1", "nem-dátum", "2026-03-15", "2", "-5", "2490", "Étkezés", "", "0", "n");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Érvénytelen dátum"));
            Assert.That(output, Does.Contain("pozitívnak"));
            Assert.That(_service.Transactions.Single().Amount, Is.EqualTo(2490m));
        });
    }

    [Test]
    public async Task Add_ListsExistingCategoriesWithoutDuplicates()
    {
        _repository.Stored.Add(CreateMarchExpense());
        _repository.Stored.Add(Transaction.Create(new DateOnly(2026, 3, 11), 500m, TransactionType.Expense, "étkezés"));

        string output = await RunSessionAsync("1", "2026-03-15", "2", "100", "Rezsi", "", "0", "n");

        Assert.That(output, Does.Contain("Eddigi kategóriák: Étkezés"));
    }

    // Listázás

    [Test]
    public async Task List_FilterByMonth_ShowsOnlyThatMonth()
    {
        _repository.Stored.Add(CreateMarchExpense());
        _repository.Stored.Add(Transaction.Create(
            new DateOnly(2026, 4, 5), 2000m, TransactionType.Expense, "Étkezés", "Áprilisi tétel"));

        string output = await RunSessionAsync("2", "2", "2026", "3", "0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Márciusi tétel"));
            Assert.That(output, Does.Not.Contain("Áprilisi tétel"));
        });
    }

    [Test]
    public async Task List_SearchInDescription_FindsMatchesIgnoringCase()
    {
        _repository.Stored.Add(CreateMarchExpense());
        _repository.Stored.Add(Transaction.Create(
            new DateOnly(2026, 4, 5), 2000m, TransactionType.Expense, "Étkezés", "Áprilisi tétel"));

        string output = await RunSessionAsync("2", "4", "MÁRCIUSI", "0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Márciusi tétel"));
            Assert.That(output, Does.Not.Contain("Áprilisi tétel"));
        });
    }

    [Test]
    public async Task List_NoTransactions_ShowsPlaceholder()
    {
        string output = await RunSessionAsync("2", "1", "0");

        Assert.That(output, Does.Contain("Nincs megjeleníthető tranzakció."));
    }

    // Módosítás

    [Test]
    public async Task Edit_ChangingOnlyTheAmount_KeepsTheOtherFieldsWhenEnterIsPressed()
    {
        Transaction original = CreateMarchExpense();
        _repository.Stored.Add(original);

        await RunSessionAsync("3", "1", "", "", "2500", "", "", "0", "n");

        Transaction edited = _service.Find(original.Id)!;
        Assert.Multiple(() =>
        {
            Assert.That(edited.Amount, Is.EqualTo(2500m));
            Assert.That(edited.Date, Is.EqualTo(original.Date));
            Assert.That(edited.Type, Is.EqualTo(original.Type));
            Assert.That(edited.Category, Is.EqualTo(original.Category));
            Assert.That(edited.Description, Is.EqualTo(original.Description));
        });
    }

    [Test]
    public async Task Edit_Cancelled_ChangesNothing()
    {
        Transaction original = CreateMarchExpense();
        _repository.Stored.Add(original);

        await RunSessionAsync("3", "0", "0");

        Assert.That(_service.Find(original.Id), Is.EqualTo(original));
    }

    // Törlés és undo

    [Test]
    public async Task Delete_Confirmed_RemovesTransaction()
    {
        _repository.Stored.Add(CreateMarchExpense());

        await RunSessionAsync("4", "1", "i", "0", "n");

        Assert.That(_service.Transactions, Is.Empty);
    }

    [Test]
    public async Task Delete_NotConfirmed_KeepsTransaction()
    {
        _repository.Stored.Add(CreateMarchExpense());

        string output = await RunSessionAsync("4", "1", "n", "0");

        Assert.Multiple(() =>
        {
            Assert.That(_service.Transactions, Has.Count.EqualTo(1));
            Assert.That(output, Does.Contain("A törlés megszakítva."));
        });
    }

    [Test]
    public async Task Undo_AfterDelete_RestoresTransaction()
    {
        _repository.Stored.Add(CreateMarchExpense());

        await RunSessionAsync("4", "1", "i", "6", "0", "n");

        Assert.That(_service.Transactions, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Undo_NothingToUndo_ShowsMessage()
    {
        string output = await RunSessionAsync("6", "0");

        Assert.That(output, Does.Contain("Nincs mit visszavonni."));
    }

    // Statisztika

    [Test]
    public async Task Statistics_WithData_ShowsBalanceAndSummaries()
    {
        _repository.Stored.Add(Transaction.Create(
            new DateOnly(2026, 3, 1), 450000m, TransactionType.Income, "Fizetés", "Márciusi bér"));
        _repository.Stored.Add(CreateMarchExpense());

        string output = await RunSessionAsync("5", "0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Egyenleg: 449,000 Ft"));
            Assert.That(output, Does.Contain("Kiadások kategóriánként"));
            Assert.That(output, Does.Contain("Havi összesítő"));
            Assert.That(output, Does.Contain("2026-03"));
        });
    }

    [Test]
    public async Task Statistics_NoData_ShowsMessageInsteadOfEmptyTables()
    {
        string output = await RunSessionAsync("5", "0");

        Assert.That(output, Does.Contain("Még nincs tranzakció"));
    }

    // Mentés

    [Test]
    public async Task Save_Explicit_PersistsAndConfirms()
    {
        string output = await RunSessionAsync("1", "2026-03-15", "2", "2490", "Étkezés", "", "7", "0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Mentve."));
            Assert.That(_repository.Stored, Has.Count.EqualTo(1));
            Assert.That(_repository.SaveCallCount, Is.EqualTo(1));
        });
    }

    [Test]
    public async Task Save_Fails_ShowsFriendlyErrorAndKeepsRunning()
    {
        _repository.SaveException = new DataAccessException("Nincs jogosultság a fájl írásához.");

        string output = await RunSessionAsync("1", "2026-03-15", "2", "2490", "Étkezés", "", "7", "0", "n");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Hiba: Nincs jogosultság a fájl írásához."));
            Assert.That(_service.HasUnsavedChanges, Is.True);
        });
    }

    [Test]
    public async Task Exit_SaveFails_StaysInMenuSoDataIsNotLost()
    {
        _repository.SaveException = new DataAccessException("Lemez megtelt.");

        string output = await RunSessionAsync("1", "2026-03-15", "2", "2490", "Étkezés", "", "0", "i", "0", "n");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Hiba: Lemez megtelt."));
            Assert.That(_repository.SaveCallCount, Is.EqualTo(1));
        });
    }

    // Konstruktor

    [Test]
    public void Constructor_NullDependencies_Throw()
    {
        StringWriter writer = new();
        InputHelper input = new(new StringReader(string.Empty), writer);
        ConsoleRenderer renderer = new(writer);

        Assert.Multiple(() =>
        {
            Assert.Throws<ArgumentNullException>(() => new ConsoleMenu(null!, input, renderer));
            Assert.Throws<ArgumentNullException>(() => new ConsoleMenu(_service, null!, renderer));
            Assert.Throws<ArgumentNullException>(() => new ConsoleMenu(_service, input, null!));
        });
    }
}
