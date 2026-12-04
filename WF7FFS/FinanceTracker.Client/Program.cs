using System.Text;

using FinanceTracker.Client;
using FinanceTracker.Core.Persistence;
using FinanceTracker.Core.Services;

using Microsoft.Extensions.DependencyInjection;

ConfigureConsole();

// Adatfájl: első parancssori argumentum, vagy a felhasználó AppData mappája.
string dataFilePath = args.Length > 0
    ? args[0]
    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FinanceTracker", "transactions.json");

// Dependency Injection
ServiceCollection services = new();
services.AddSingleton<ITransactionRepository>(_ => new JsonTransactionRepository(dataFilePath));
services.AddSingleton<TransactionService>();
services.AddSingleton(_ => new InputHelper(Console.In, Console.Out));
services.AddSingleton(_ => new ConsoleRenderer(Console.Out, useColors: true));
services.AddSingleton<ConsoleMenu>();

try
{
    // ServiceProvider IDisposable
    using ServiceProvider provider = services.BuildServiceProvider();

    ConsoleMenu menu = provider.GetRequiredService<ConsoleMenu>();
    await menu.RunAsync();
}
catch (Exception ex)
{
    // Végső exception kezelő: a várt hibákat a menü kezeli, ide csak az ismeretlen hibák jutnak.
    Console.WriteLine($"Váratlan hiba: {ex.Message}");
    Environment.ExitCode = 1;
}

static void ConfigureConsole()
{
    try
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
    }
    catch (IOException)
    {
        // Nincs csatlakoztatott konzol.
    }
}
