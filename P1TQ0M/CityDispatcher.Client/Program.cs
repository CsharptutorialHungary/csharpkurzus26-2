using CityDispatcher.Core;
using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;
using System.Text.Json;

namespace CityDispatcher.Client;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            City budapest = new City("Budapest", 500, new Position(0, 0));
            City szeged = new City("Szeged", 100, new Position(4, 3));
            City pecs = new City("Pecs", 80, new Position(8, 2));
            
            TransportNetwork network = new TransportNetwork(budapest);

            network.AddCity(szeged);
            network.AddCity(pecs);
            network.EnableTransport(budapest.Id, TransportType.Train);
            network.EnableTransport(szeged.Id, TransportType.Train);
            network.AddConnection(budapest.Id, szeged.Id, TransportType.Bus);
            network.AddConnection(budapest.Id, szeged.Id, TransportType.Train);

            Console.WriteLine($"Capital: {network.Capital.Name}");
            Console.WriteLine($"Number of cities: {network.Cities.Count}");
            Console.WriteLine($"Number of connections: {network.Connections.Count}");

            Console.WriteLine("\nCities:");

            foreach (City city in network.GetCitiesByPopulation())
            {
                Console.WriteLine($"{city.Name} population: {city.Population}");
            }

            Console.WriteLine("\nConnections:");

            foreach (Connection connection in network.Connections)
            {
                City firstCity = network.GetCity(connection.FirstCityId);
                City secondCity = network.GetCity(connection.SecondCityId);

                Console.WriteLine($"{firstCity.Name} - {secondCity.Name} | " + 
                    $"{connection.TransportType} | {connection.Distance} km");
            }

            Console.WriteLine("\nSzeged connections:");

            foreach (Connection connection in network.GetConnections(szeged.Id))
            {
                Console.WriteLine($"{connection.TransportType}, {connection.Distance} km");
            }

            SaveManager.Save(network, "network.json");
            Console.WriteLine("\nSave successfull.");

            TransportNetwork loadedNetwork = SaveManager.Load("network.json");

            Console.WriteLine("\nLoaded network:");
            Console.WriteLine($"Capital: {loadedNetwork.Capital.Name}");
            Console.WriteLine($"Number of cities: {loadedNetwork.Cities.Count}");
            Console.WriteLine($"Number of connections: {loadedNetwork.Connections.Count}");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
        catch (IOException e)
        {
            Console.WriteLine($"File error: {e.Message}");
        }
        catch (JsonException e)
        {
            Console.WriteLine($"JSON error: {e.Message}");
        }
    }
}