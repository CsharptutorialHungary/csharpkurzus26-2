using System.Globalization;
using System.Text;
using FoldNyilvantarto.Models;
using FoldNyilvantarto.Services;

namespace FoldNyilvantarto;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        FieldService fieldService = new FieldService();
        FieldFileService fieldFileService = new FieldFileService();

        while (true)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            ShowMenu();
            Console.Write("Válassz egy menüpontot: ");

            string? input = Console.ReadLine();
            if (input is null)
            {
                break;
            }

            if (!int.TryParse(input, out int choice) || choice < 0 || choice > 8)
            {
                Console.WriteLine();
                Console.WriteLine("Érvénytelen menüpont!");
                Console.WriteLine("Kérlek, válassz egy számot 0 és 8 között.");
                WaitForEnter();
                continue;
            }

            switch (choice)
            {
                case 0:
                    Console.WriteLine();
                    Console.WriteLine("Köszönjük, hogy a FöldNyilvántartó programot használtad!");
                    Console.WriteLine("Viszontlátásra!");
                    return;
                case 1:
                    if (!AddField(fieldService))
                    {
                        return;
                    }
                    break;
                case 2:
                    ShowAllFields(fieldService);
                    break;
                case 3:
                    if (!UpdateField(fieldService))
                    {
                        return;
                    }
                    break;
                case 4:
                    ShowSearchAndSortMenu(fieldService);
                    break;
                case 5:
                    ShowExpectedYield(fieldService);
                    break;
                case 6:
                    ShowStatistics(fieldService);
                    break;
                case 7:
                    SaveFieldsToFile(fieldService, fieldFileService);
                    break;
                case 8:
                    LoadFieldsFromFile(fieldService, fieldFileService);
                    break;
            }

            WaitForEnter();
        }
    }

    private static void ShowAllFields(FieldService fieldService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("          FÖLDTERÜLETEK LISTÁJA");
        Console.WriteLine("========================================");
        Console.WriteLine();

        IReadOnlyList<Field> fields = fieldService.GetAllFields();
        if (fields.Count == 0)
        {
            Console.WriteLine("Jelenleg nincs nyilvántartott földterület.");
            return;
        }

        Console.WriteLine($"Nyilvántartott földterületek száma: {fields.Count}");
        Console.WriteLine();
        foreach (Field field in fields)
        {
            ShowFieldDetails(field);
        }
        Console.WriteLine("----------------------------------------");
    }

    private static void ShowSearchAndSortMenu(FieldService fieldService)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("        KERESÉS ÉS RENDEZÉS");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("1. Keresés növény szerint");
            Console.WriteLine("2. Földterületek rendezése méret szerint");
            Console.WriteLine("0. Vissza a főmenübe");
            Console.WriteLine();
            Console.Write("Válassz egy menüpontot: ");

            string? input = Console.ReadLine();
            if (input is null)
            {
                return;
            }

            if (!int.TryParse(input, out int choice) || choice < 0 || choice > 2)
            {
                Console.WriteLine("Érvénytelen menüpont! Kérlek, válassz 0, 1 vagy 2 közül.");
                continue;
            }

            switch (choice)
            {
                case 0:
                    return;
                case 1:
                    if (!SearchFieldsByCrop(fieldService))
                    {
                        return;
                    }
                    WaitForEnter("Nyomj Entert a keresés és rendezés menübe való visszatéréshez...");
                    break;
                case 2:
                    ShowFieldsOrderedByArea(fieldService);
                    WaitForEnter("Nyomj Entert a keresés és rendezés menübe való visszatéréshez...");
                    break;
            }
        }
    }

    private static bool SearchFieldsByCrop(FieldService fieldService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("           KERESÉS NÖVÉNY SZERINT");
        Console.WriteLine("========================================");
        Console.WriteLine();

        string? cropType = ReadRequiredText("Add meg a keresett növényt: ");
        if (cropType is null)
        {
            return false;
        }

        IReadOnlyList<Field> fields = fieldService.SearchFieldsByCrop(cropType);
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("           KERESÉSI EREDMÉNYEK");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine($"Keresett növény: {cropType}");

        if (fields.Count == 0)
        {
            Console.WriteLine("Nem található földterület a megadott növénnyel.");
            return true;
        }

        Console.WriteLine($"Találatok száma: {fields.Count}");
        Console.WriteLine();
        foreach (Field field in fields)
        {
            ShowFieldDetails(field);
        }
        Console.WriteLine("----------------------------------------");
        return true;
    }

    private static void ShowFieldsOrderedByArea(FieldService fieldService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("       FÖLDTERÜLETEK MÉRET SZERINT");
        Console.WriteLine("========================================");
        Console.WriteLine();

        IReadOnlyList<Field> fields = fieldService.GetFieldsOrderedByArea();
        if (fields.Count == 0)
        {
            Console.WriteLine("Jelenleg nincs nyilvántartott földterület.");
            return;
        }

        CultureInfo hungarianCulture = CultureInfo.GetCultureInfo("hu-HU");
        foreach (Field field in fields)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Név: {field.Name}");
            Console.WriteLine($"Terület: {field.AreaHectares.ToString(hungarianCulture)} hektár");
            Console.WriteLine($"Növény: {field.CropType}");
        }
        Console.WriteLine("----------------------------------------");
    }

    private static void ShowFieldDetails(Field field)
    {
        CultureInfo hungarianCulture = CultureInfo.GetCultureInfo("hu-HU");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine($"Azonosító: {field.Id}");
        Console.WriteLine($"Név: {field.Name}");
        Console.WriteLine($"Terület: {field.AreaHectares.ToString(hungarianCulture)} hektár");
        Console.WriteLine($"Termesztett növény: {field.CropType}");
        Console.WriteLine($"Várható hozam: {field.ExpectedYieldPerHectare.ToString(hungarianCulture)} tonna/hektár");
        Console.WriteLine($"Művelési állapot: {field.Status}");
    }

    private static void ShowExpectedYield(FieldService fieldService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("       VÁRHATÓ TERMÉSMENNYISÉG");
        Console.WriteLine("========================================");
        Console.WriteLine();

        IReadOnlyList<Field> fields = fieldService.GetAllFields();
        if (fields.Count == 0)
        {
            Console.WriteLine("Jelenleg nincs nyilvántartott földterület.");
            return;
        }

        CultureInfo hungarianCulture = CultureInfo.GetCultureInfo("hu-HU");
        foreach (Field field in fields)
        {
            double expectedYield = fieldService.CalculateExpectedYield(field);
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Földterület: {field.Name}");
            Console.WriteLine($"Terület: {field.AreaHectares.ToString(hungarianCulture)} hektár");
            Console.WriteLine($"Várható hozam: {field.ExpectedYieldPerHectare.ToString(hungarianCulture)} tonna/hektár");
            Console.WriteLine($"Várható termés: {expectedYield.ToString(hungarianCulture)} tonna");
        }

        Console.WriteLine("----------------------------------------");
        Console.WriteLine();
        Console.WriteLine($"Összes várható termés: {fieldService.CalculateTotalExpectedYield().ToString(hungarianCulture)} tonna");
    }

    private static void ShowStatistics(FieldService fieldService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("        GAZDASÁGI STATISZTIKÁK");
        Console.WriteLine("========================================");
        Console.WriteLine();

        IReadOnlyList<Field> fields = fieldService.GetAllFields();
        CultureInfo hungarianCulture = CultureInfo.GetCultureInfo("hu-HU");

        Console.WriteLine($"Földterületek száma: {fields.Count}");
        Console.WriteLine();
        Console.WriteLine($"Összes terület: {fieldService.GetTotalArea().ToString(hungarianCulture)} hektár");
        Console.WriteLine();
        Console.WriteLine($"Átlagos területméret: {fieldService.GetAverageArea().ToString(hungarianCulture)} hektár");
        Console.WriteLine();
        Console.WriteLine("Legnagyobb földterület:");

        Field? largestField = fieldService.GetLargestField();
        if (largestField is null)
        {
            Console.WriteLine("Nincs nyilvántartott földterület.");
        }
        else
        {
            Console.WriteLine($"{largestField.Name} ({largestField.AreaHectares.ToString(hungarianCulture)} hektár)");
        }

        Console.WriteLine();
        Console.WriteLine($"Teljes várható termés: {fieldService.CalculateTotalExpectedYield().ToString(hungarianCulture)} tonna");
    }

    private static void SaveFieldsToFile(FieldService fieldService, FieldFileService fieldFileService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("             ADATOK MENTÉSE");
        Console.WriteLine("========================================");
        Console.WriteLine();

        try
        {
            IReadOnlyList<Field> fields = fieldService.GetAllFields();
            fieldFileService.SaveFields(fields);
            Console.WriteLine("A földterületek sikeresen elmentve!");
            Console.WriteLine();
            Console.WriteLine($"Mentett földterületek száma: {fields.Count}");
            Console.WriteLine($"Fájl: {fieldFileService.FilePath}");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Hiba történt a mentés során: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Nincs jogosultság a fájl mentéséhez: {exception.Message}");
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine($"A fájl mentése nem támogatott: {exception.Message}");
        }
        catch (System.Text.Json.JsonException exception)
        {
            Console.WriteLine($"Az adatok JSON-formátumba alakítása nem sikerült: {exception.Message}");
        }
    }

    private static void LoadFieldsFromFile(FieldService fieldService, FieldFileService fieldFileService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("            ADATOK BETÖLTÉSE");
        Console.WriteLine("========================================");
        Console.WriteLine();

        try
        {
            List<Field> fields = fieldFileService.LoadFields();
            fieldService.ReplaceAllFields(fields);
            Console.WriteLine("A földterületek sikeresen betöltve!");
            Console.WriteLine();
            Console.WriteLine($"Betöltött földterületek száma: {fields.Count}");
            Console.WriteLine($"Fájl: {fieldFileService.FilePath}");
        }
        catch (InvalidDataException exception)
        {
            Console.WriteLine($"A mentési fájl tartalma érvénytelen: {exception.Message}");
        }
        catch (IOException exception)
        {
            Console.WriteLine($"Hiba történt a betöltés során: {exception.Message}");
        }
        catch (UnauthorizedAccessException exception)
        {
            Console.WriteLine($"Nincs jogosultság a fájl olvasásához: {exception.Message}");
        }
        catch (System.Text.Json.JsonException exception)
        {
            Console.WriteLine($"A mentési fájl JSON-tartalma hibás: {exception.Message}");
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine($"A fájl tartalma nem tölthető be: {exception.Message}");
        }
    }

    private static bool AddField(FieldService fieldService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("       ÚJ FÖLDTERÜLET HOZZÁADÁSA");
        Console.WriteLine("========================================");
        Console.WriteLine();

        string? name = ReadRequiredText("Földterület neve: ");
        if (name is null) return false;

        double? area = ReadNumber("Terület mérete (hektár): ", false);
        if (area is null) return false;

        string? cropType = ReadRequiredText("Termesztett növény: ");
        if (cropType is null) return false;

        double? expectedYield = ReadNumber("Várható terméshozam (tonna/hektár): ", true);
        if (expectedYield is null) return false;

        string? status = ReadRequiredText("Művelési állapot: ");
        if (status is null) return false;

        Field field = new Field(fieldService.GetNextId(), name, area.Value, cropType, expectedYield.Value, status);
        fieldService.AddField(field);

        Console.WriteLine();
        Console.WriteLine("A földterület sikeresen hozzáadva!");
        Console.WriteLine();
        Console.WriteLine($"Azonosító: {field.Id}");
        Console.WriteLine($"Név: {field.Name}");
        Console.WriteLine($"Terület: {field.AreaHectares} hektár");
        Console.WriteLine($"Növény: {field.CropType}");
        Console.WriteLine($"Várható hozam: {field.ExpectedYieldPerHectare} tonna/hektár");
        Console.WriteLine($"Állapot: {field.Status}");
        return true;
    }

    private static bool UpdateField(FieldService fieldService)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine("        FÖLDTERÜLET MÓDOSÍTÁSA");
        Console.WriteLine("========================================");
        Console.WriteLine();

        int? id = ReadPositiveId("Add meg a földterület azonosítóját: ");
        if (id is null)
        {
            return false;
        }

        Field? existingField = null;
        foreach (Field field in fieldService.GetAllFields())
        {
            if (field.Id == id.Value)
            {
                existingField = field;
                break;
            }
        }

        if (existingField is null)
        {
            Console.WriteLine("Nem található földterület ezzel az azonosítóval.");
            return true;
        }

        Console.WriteLine();
        Console.WriteLine("Jelenlegi adatok:");
        ShowFieldDetails(existingField);
        Console.WriteLine();
        Console.WriteLine("Add meg az új adatokat!");
        Console.WriteLine();

        string? name = ReadRequiredText("Új név: ");
        if (name is null) return false;

        double? area = ReadNumber("Új terület (hektár): ", false);
        if (area is null) return false;

        string? cropType = ReadRequiredText("Új növény: ");
        if (cropType is null) return false;

        double? expectedYield = ReadNumber("Új várható hozam: ", true);
        if (expectedYield is null) return false;

        string? status = ReadRequiredText("Új állapot: ");
        if (status is null) return false;

        Field updatedField = existingField with
        {
            Name = name,
            AreaHectares = area.Value,
            CropType = cropType,
            ExpectedYieldPerHectare = expectedYield.Value,
            Status = status
        };

        if (!fieldService.UpdateField(updatedField))
        {
            Console.WriteLine("A földterület módosítása nem sikerült.");
            return true;
        }

        Console.WriteLine();
        Console.WriteLine("A földterület sikeresen módosítva!");
        return true;
    }

    private static int? ReadPositiveId(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                Console.WriteLine("\nA bevitel megszakadt.");
                return null;
            }

            if (int.TryParse(input, out int id) && id > 0)
            {
                return id;
            }

            Console.WriteLine("Kérlek, adj meg egy pozitív egész azonosítót!");
        }
    }

    private static string? ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                Console.WriteLine("\nA bevitel megszakadt; a földterület nem lett hozzáadva.");
                return null;
            }

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }

            Console.WriteLine("Az érték nem lehet üres. Kérlek, próbáld újra!");
        }
    }

    private static double? ReadNumber(string prompt, bool allowZero)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                Console.WriteLine("\nA bevitel megszakadt; a földterület nem lett hozzáadva.");
                return null;
            }

            bool parsed = double.TryParse(input, NumberStyles.Float, CultureInfo.GetCultureInfo("hu-HU"), out double value)
                || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

            if (parsed && double.IsFinite(value) && (allowZero ? value >= 0 : value > 0))
            {
                return value;
            }

            Console.WriteLine(allowZero
                ? "Kérlek, adj meg egy nem negatív, véges számot!"
                : "Kérlek, adj meg egy pozitív, véges számot!");
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("           FÖLDNYILVÁNTARTÓ");
        Console.WriteLine("     Mezőgazdasági területek kezelése");
        Console.WriteLine("========================================");
        Console.WriteLine();
        Console.WriteLine("1. Új földterület hozzáadása");
        Console.WriteLine("2. Földterületek listázása");
        Console.WriteLine("3. Földterület módosítása");
        Console.WriteLine("4. Keresés és rendezés");
        Console.WriteLine("5. Várható termés kiszámítása");
        Console.WriteLine("6. Gazdasági statisztikák");
        Console.WriteLine("7. Adatok mentése");
        Console.WriteLine("8. Adatok betöltése");
        Console.WriteLine("0. Kilépés");
        Console.WriteLine();
        Console.WriteLine("----------------------------------------");
    }

    private static void ShowPlaceholder(string title)
    {
        Console.WriteLine();
        Console.WriteLine(title);
        Console.WriteLine();
        Console.WriteLine("Ez a funkció még nincs megvalósítva.");
    }

    private static void WaitForEnter(string prompt = "Nyomj Entert a főmenühöz való visszatéréshez...")
    {
        Console.WriteLine();
        Console.WriteLine(prompt);
        Console.ReadLine();
    }
}
