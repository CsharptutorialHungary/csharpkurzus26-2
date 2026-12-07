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
                    AddCapital();
                    break;

                case "addcity":
                    AddCity();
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
        Console.WriteLine("addcapital - Creates the capital city");
        Console.WriteLine("addcity - Adds a new city");
        Console.WriteLine("exit - Exit the application");
    }

    private void AddCapital()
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

    private void AddCity()
    {
        if (_network == null)
        {
            Console.WriteLine("You must declare a capital city first.");
            return;
        }

        Console.Write("City name: ");
        string? name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Invalid name.");
            return;
        }

        Console.Write("Population: ");
        string? input = Console.ReadLine();

        bool isValid = int.TryParse(input, out int population);

        if (!isValid || population <= 0)
        {
            Console.WriteLine("Invalid population.");
            return;
        }

        Console.Write("X coordinate: ");
        bool isValidX = int.TryParse(Console.ReadLine(), out int x);

        Console.Write("Y coordinate: ");
        bool isValidY = int.TryParse(Console.ReadLine(), out int y);

        if (!isValidX || !isValidY)
        {
            Console.WriteLine("Invalid coordinates.");
            return;
        }

        try
        {
            City city = new City(name.Trim(), population, new Position(x, y));

            _network.AddCity(city);

            Console.WriteLine("City successfully added.");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }
}