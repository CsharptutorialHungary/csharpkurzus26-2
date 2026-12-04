using FinanceTracker.Core.Comparers;
using FinanceTracker.Core.Exceptions;
using FinanceTracker.Core.Models;
using FinanceTracker.Core.Queries;
using FinanceTracker.Core.Services;

namespace FinanceTracker.Client;

// Console menu
public sealed class ConsoleMenu
{
    private const int MaxChoice = 7;

    private readonly TransactionService _service;
    private readonly InputHelper _input;
    private readonly ConsoleRenderer _renderer;

    public ConsoleMenu(TransactionService service, InputHelper input, ConsoleRenderer renderer)
    {
        ArgumentNullException.ThrowIfNull(service);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(renderer);
        _service = service;
        _input = input;
        _renderer = renderer;
    }

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.Today);

    public async Task RunAsync()
    {
        try
        {
            if (!await TryLoadAsync())
            {
                return;
            }

            bool running = true;
            while (running)
            {
                ShowMenu();
                int choice = _input.ReadInt("Választás", 0, MaxChoice);
                running = await ExecuteAsync(choice);
            }
        }
        catch (EndOfStreamException)
        {
            _renderer.WriteMessage(string.Empty);
            _renderer.WriteMessage("A bemenet véget ért, a program kilép.");
        }
    }

    // Betölti a mentett adatokat. Hiba esetén indulhat üres adatokkal.
    private async Task<bool> TryLoadAsync()
    {
        try
        {
            await _service.LoadAsync();
            _renderer.WriteMessage($"{_service.Transactions.Count} tranzakció betöltve.");
            return true;
        }
        catch (DataAccessException ex)
        {
            _renderer.WriteError(ex.Message);
            return _input.ReadYesNo("Folytatod üres adatokkal? A következő mentés felülírja a hibás fájlt");
        }
    }

    private void ShowMenu()
    {
        string unsavedMark = _service.HasUnsavedChanges ? " *" : string.Empty;

        _renderer.WriteHeading("FinanceTracker");
        _renderer.WriteMessage("1. Új tranzakció felvétele");
        _renderer.WriteMessage("2. Tranzakciók listázása, keresése");
        _renderer.WriteMessage("3. Tranzakció módosítása");
        _renderer.WriteMessage("4. Tranzakció törlése");
        _renderer.WriteMessage("5. Statisztikák");
        _renderer.WriteMessage("6. Utolsó művelet visszavonása");
        _renderer.WriteMessage($"7. Mentés{unsavedMark}");
        _renderer.WriteMessage("0. Kilépés");
    }

    // Végrehajtja a választott műveletet.
    // igaz -> menü tovább fut
    // hamis -> exit
    private async Task<bool> ExecuteAsync(int choice)
    {
        try
        {
            switch (choice)
            {
                case 1:
                    AddTransaction();
                    break;
                case 2:
                    ListTransactions();
                    break;
                case 3:
                    EditTransaction();
                    break;
                case 4:
                    DeleteTransaction();
                    break;
                case 5:
                    ShowStatistics();
                    break;
                case 6:
                    UndoLast();
                    break;
                case 7:
                    await SaveChangesAsync();
                    break;
                case 0:
                    return await ConfirmExitAsync();
            }
        }
        catch (FinanceTrackerException ex)
        {
            _renderer.WriteError(ex.Message);
        }

        return true;
    }

    private void AddTransaction()
    {
        ShowExistingCategories();

        DateOnly date = _input.ReadDate("Dátum", Today);
        TransactionType type = _input.ReadType("Típus");
        decimal amount = _input.ReadAmount("Összeg (Ft)");
        string category = _input.ReadRequiredText("Kategória");
        string description = _input.ReadOptionalText("Leírás (elhagyható)");

        Transaction transaction = new TransactionBuilder()
            .OnDate(date)
            .OfType(type)
            .WithAmount(amount)
            .InCategory(category)
            .Described(description)
            .Build();

        _service.Add(transaction);
        _renderer.WriteSuccess("A tranzakció felvéve.");
    }

    private void ListTransactions()
    {
        _renderer.WriteMessage("1. Összes  2. Hónap szerint  3. Kategória szerint  4. Keresés a leírásban  5. Időszak");
        int choice = _input.ReadInt("Szűrés", 1, 5);

        IEnumerable<Transaction> query = _service.Transactions;

        switch (choice)
        {
            case 2:
                int year = _input.ReadInt("Év", 1900, 2100);
                int month = _input.ReadInt("Hónap", 1, 12);
                query = query.InMonth(year, month);
                break;
            case 3:
                query = query.OfCategory(_input.ReadRequiredText("Kategória"));
                break;
            case 4:
                query = query.SearchDescription(_input.ReadRequiredText("Keresett szöveg"));
                break;
            case 5:
                DateOnly start = _input.ReadDate("Kezdő dátum");
                DateOnly end = _input.ReadDate("Záró dátum");
                query = query.InPeriod(start, end);
                break;
        }

        List<Transaction> result = query.ToList();
        _renderer.WriteTransactionTable(result, numbered: false);

        if (result.Count > 0)
        {
            _renderer.WriteLabeled("Tételek száma", result.Count.ToString());
            _renderer.WriteLabeled("Egyenleg", _renderer.FormatMoney(result.Balance()));
        }
    }

    private void EditTransaction()
    {
        Transaction? current = PickTransaction("Módosítandó tétel száma");
        if (current is null)
        {
            return;
        }

        _renderer.WriteMessage("Enter = a jelenlegi érték marad.");
        DateOnly date = _input.ReadDate("Dátum", current.Date);
        TransactionType type = _input.ReadType("Típus", current.Type);
        decimal amount = _input.ReadAmount("Összeg (Ft)", current.Amount);
        string category = _input.ReadRequiredText("Kategória", current.Category);
        string description = _input.ReadOptionalText("Leírás (- = törlés)", current.Description);

        // A with kifejezés új példányt készít, de az Id változatlan marad, a validáció újra lefut.
        Transaction updated = current with
        {
            Date = date,
            Type = type,
            Amount = amount,
            Category = category,
            Description = description
        };

        _service.Update(updated);
        _renderer.WriteSuccess("A tranzakció módosítva.");
    }

    private void DeleteTransaction()
    {
        Transaction? selected = PickTransaction("Törlendő tétel száma");
        if (selected is null)
        {
            return;
        }

        string summary = $"{ConsoleRenderer.FormatDate(selected.Date)}, {selected.Category}, {_renderer.FormatMoney(selected.Amount)}";
        if (!_input.ReadYesNo($"Biztosan törlöd ({summary})?"))
        {
            _renderer.WriteMessage("A törlés megszakítva.");
            return;
        }

        _service.Remove(selected.Id);
        _renderer.WriteSuccess("A tranzakció törölve. (A 6. menüponttal visszavonható.)");
    }

    private void ShowStatistics()
    {
        IReadOnlyList<Transaction> all = _service.Transactions;
        if (all.Count == 0)
        {
            _renderer.WriteMessage("Még nincs tranzakció, nincs miből statisztikát készíteni.");
            return;
        }

        _renderer.WriteHeading("Statisztikák");
        _renderer.WriteLabeled("Egyenleg", _renderer.FormatMoney(all.Balance()));
        _renderer.WriteLabeled("Kiadások átlaga", _renderer.FormatMoney(all.AverageExpense()));
        _renderer.WriteLabeled("Legnagyobb kiadás", _renderer.FormatBrief(all.LargestExpense()));
        _renderer.WriteLabeled("Legkisebb kiadás", _renderer.FormatBrief(all.SmallestExpense()));
        _renderer.WriteLabeled("Legutóbbi tétel", _renderer.FormatBrief(all.LatestTransaction()));

        _renderer.WriteHeading("Kiadások kategóriánként");
        _renderer.WriteCategorySummaries(all.Expenses().SummarizeByCategory().ToList());

        _renderer.WriteHeading("Havi összesítő");
        _renderer.WriteMonthlySummaries(all.MonthlySummaries().ToList());

        _renderer.WriteHeading("5 legnagyobb kiadás");
        _renderer.WriteTransactionTable(all.TopExpenses(5).ToList(), numbered: false);
    }

    private void UndoLast()
    {
        if (_service.Undo())
        {
            _renderer.WriteSuccess("Az utolsó művelet visszavonva.");
        }
        else
        {
            _renderer.WriteMessage("Nincs mit visszavonni.");
        }
    }

    private async Task SaveChangesAsync()
    {
        await _service.SaveAsync();
        _renderer.WriteSuccess("Mentve.");
    }

    // Kilépés: ha nem mentettél felajánlja a mentést.
    // Mentési hibánál nem lép ki, hogy ne vesszenek el az adatok.
    private async Task<bool> ConfirmExitAsync()
    {
        if (!_service.HasUnsavedChanges)
        {
            return false;
        }

        if (_input.ReadYesNo("Van mentetlen változás. Mented kilépés előtt?"))
        {
            await SaveChangesAsync();
        }

        return false;
    }

    // Kilistázza a tételeket sorszámmal, és a választott tételt adja vissza (0 = mégse, ekkor null)
    private Transaction? PickTransaction(string prompt)
    {
        IReadOnlyList<Transaction> all = _service.Transactions;
        if (all.Count == 0)
        {
            _renderer.WriteMessage("Még nincs tranzakció.");
            return null;
        }

        _renderer.WriteTransactionTable(all, numbered: true);
        int number = _input.ReadInt($"{prompt} (0 = mégse)", 0, all.Count);
        return number == 0 ? null : all[number - 1];
    }

    private void ShowExistingCategories()
    {
        List<string> categories = _service.Transactions
            .Select(t => t.Category)
            .Distinct(CategoryComparer.Instance)
            .Order()
            .ToList();

        if (categories.Count > 0)
        {
            _renderer.WriteMessage($"Eddigi kategóriák: {string.Join(", ", categories)}");
        }
    }
}
