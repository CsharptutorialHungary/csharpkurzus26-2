using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Client;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            City budapest = new City("Budapest", 500, new Position(0, 0));
            City szeged = new City("Szeged", 100, new Position(4, 3));

            TransportNetwork network = new TransportNetwork(budapest);

            network.AddCity(szeged);
            network.EnableTransport(budapest.Id, TransportType.Train);
            network.EnableTransport(szeged.Id, TransportType.Train);

            Console.WriteLine($"Budapest has train: {budapest.HasTransport(TransportType.Train)}");
            Console.WriteLine($"Szeged has train: {szeged.HasTransport(TransportType.Train)}");

            Connection connection = new Connection(budapest, szeged, TransportType.Bus);

            Console.WriteLine($"""
                First city:
                Id: {budapest.Id}
                Name: {budapest.Name}
                Population: {budapest.Population}
                Position: {budapest.Position}

                Second city:
                Id: {szeged.Id}
                Name: {szeged.Name}
                Population: {szeged.Population}
                Position: {szeged.Position}

                Distance: {connection.Distance}

                Transport network:
                Capital: {network.Capital.Name}
                Number of cities: {network.Cities.Count}
                Number of connections: {network.Connections.Count}
                """);
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Error: {e.Message}");
        }
    }
}