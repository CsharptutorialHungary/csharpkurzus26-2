using CityDispatcher.Core;
using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;
using System.Text.Json;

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

                case "addcapital":
                    AddCapital();
                    break;

                case "addcity":
                    AddCity();
                    break;

                case "list":
                    ShowCities();
                    break;

                case "addtransport":
                    EnableTransport();
                    break;

                case "clear":
                    Console.Clear();
                    break;

                case "connect":
                    ConnectCities();
                    break;

                case "connections":
                    ShowConnections();
                    break;

                case "save":
                    SaveNetwork();
                    break;

                case "load":
                    LoadNetwork();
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
        Console.WriteLine("list - Shows all cities");
        Console.WriteLine("addtransport - Enable a transport type");
        Console.WriteLine("clear - Clear the console");
        Console.WriteLine("connect - Connect two cities");
        Console.WriteLine("connections - List all or filter connections by city");
        Console.WriteLine("save - Save the network");
        Console.WriteLine("load - Load the network");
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
    private void ShowCities()
    {
        if (_network == null)
        {
            Console.WriteLine("No network exists.");
            return;
        }

        foreach (City city in _network.GetCitiesByPopulation())
        {
            Console.WriteLine($"{city.Name} | Population: {city.Population} | Position: ({city.Position.X}, {city.Position.Y})");
        }
    }

    private City? FindCity(string? name)
    {
        if (_network == null)
            return null;

        foreach (City city in _network.Cities)
        {
            if (city.Name == name)
                return city;
        }

        return null;
    }

    private void EnableTransport()
    {
        if (_network == null)
        {
            Console.WriteLine("No network exists.");
            return;
        }

        Console.Write("City name: ");
        string? name = Console.ReadLine();

        City? city = FindCity(name);

        if (city == null)
        {
            Console.WriteLine("City not found.");
            return;
        }

        Console.WriteLine("Available transport types:");
        Console.WriteLine("Bus, Train, Tram, Trolley, Metro");

        Console.Write("Transport type: ");
        string? input = Console.ReadLine();

        bool isValid = Enum.TryParse(input, true, out TransportType transportType);

        if (!isValid || !Enum.IsDefined(transportType))
        {
            Console.WriteLine("Invalid transport type.");
            return;
        }

        try
        {
            _network.EnableTransport(city.Id, transportType);

            Console.WriteLine("Transport successfully created.");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }

    private void ConnectCities()
    {
        if (_network == null)
        {
            Console.WriteLine("No network exists.");
            return;
        }

        Console.Write("First city name: ");
        string? firstName = Console.ReadLine();

        Console.Write("Second city name: ");
        string? secondName = Console.ReadLine();

        City? firstCity = FindCity(firstName);
        City? secondCity = FindCity(secondName);

        if (firstCity == null || secondCity == null)
        {
            Console.WriteLine("City not found.");
            return;
        }

        Console.WriteLine("Available transport types:");
        Console.WriteLine("Bus, Train, Tram, Trolley, Metro");

        Console.Write("Transport type: ");
        string? input = Console.ReadLine();

        bool isValid = Enum.TryParse(input, true, out TransportType transportType);

        if (!isValid || !Enum.IsDefined(transportType))
        {
            Console.WriteLine("Invalid transport type.");
            return;
        }

        try
        {
            _network.AddConnection(firstCity.Id, secondCity.Id, transportType);

            Console.WriteLine("Cities successfully connected.");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private void ShowConnections()
    {
        if (_network == null)
        {
            Console.WriteLine("No network exists.");
            return;
        }

        Console.Write("City name (leave empty to list all): ");
        string? name = Console.ReadLine();

        IReadOnlyList<Connection> connections;

        if (string.IsNullOrWhiteSpace(name))
        {
            connections = _network.Connections;
        }
        else
        {
            City? city = FindCity(name.Trim());

            if (city == null)
            {
                Console.WriteLine("City not found.");
                return;
            }

            connections = _network.GetConnections(city.Id);
        }

        if (connections.Count == 0)
        {
            Console.WriteLine("No connections exist.");
            return;
        }

        foreach (Connection connection in connections)
        {
            City firstCity = _network.GetCity(connection.FirstCityId);
            City secondCity = _network.GetCity(connection.SecondCityId);

            Console.WriteLine($"{firstCity.Name} - {secondCity.Name} | {connection.TransportType} | {connection.Distance:F2} km");
        }
    }

    private void SaveNetwork()
    {
        if (_network == null)
        {
            Console.WriteLine("No network exists.");
            return;
        }

        try
        {
            SaveManager.Save(_network, "network.json");

            Console.WriteLine("Network successfully saved.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"File error: {e.Message}");
        }
        catch (UnauthorizedAccessException e)
        {
            Console.WriteLine($"Access error: {e.Message}");
        }
    }

    private void LoadNetwork()
    {
        try
        {
            _network = SaveManager.Load("network.json");

            Console.WriteLine("Network successfully loaded.");
        }
        catch (IOException e)
        {
            Console.WriteLine($"File error: {e.Message}");
        }
        catch (UnauthorizedAccessException e)
        {
            Console.WriteLine($"Access error: {e.Message}");
        }
        catch (JsonException e)
        {
            Console.WriteLine($"JSON error: {e.Message}");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }
}