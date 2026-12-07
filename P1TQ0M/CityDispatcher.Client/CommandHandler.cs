using CityDispatcher.Core;
using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Client;

internal class CommandHandler
{
    private TransportNetwork? _network;
    public void Run()
    {
        Console.WriteLine("Type 'help' to see available commands.");

        while (true)
        {
            Console.Write("> ");

            string? command = Console.ReadLine();

            if (command == null)
                return;

            switch (command.Trim().ToLowerInvariant())
            {
                case "help":
                    ShowHelp();
                    break;

                case "exit":
                    Console.WriteLine("Exiting.");
                    return;

                case "new":
                    CreateNetwork();
                    break;

                default:
                    Console.WriteLine("Unknown command.");
                    break;
            }
        }
    }

    private void ShowHelp()
    {
        Console.WriteLine("Available commands:");
        Console.WriteLine("new - Create new network");
        Console.WriteLine("exit - Exit the application");
    }

    private void CreateNetwork()
    {
        if (_network != null)
        {
            Console.WriteLine("Network already exists.");
            return;
        }

        Console.Write("Capital name: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid city name.");
            return;
        }

        Console.Write("Population: ");

        if (!int.TryParse(Console.ReadLine(), out int population) || population <= 0)
        {
            Console.WriteLine("Invalid population.");
            return;
        }

        City capital = new City(name.Trim(), population, new Position(0, 0));

        _network = new TransportNetwork(capital);

        Console.WriteLine("Network created.");
    }
}