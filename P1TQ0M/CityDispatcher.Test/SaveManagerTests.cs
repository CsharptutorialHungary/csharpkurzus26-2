using CityDispatcher.Core;
using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Tests;

public class SaveManagerTest
{
    [Test]
    public void SaveAndLoad_PreservesNetwork()
    {
        City capital = new City("Budapest", 500, new Position(0, 0));
        City city = new City("Szeged", 100, new Position(4, 3));

        TransportNetwork network = new TransportNetwork(capital);
        network.AddCity(city);

        network.EnableTransport(capital.Id, TransportType.Train);
        network.EnableTransport(city.Id, TransportType.Train);

        network.AddConnection(capital.Id, city.Id, TransportType.Train);

        string filePath = Path.GetTempFileName();

        try
        {
            SaveManager.Save(network, filePath);

            TransportNetwork loadedNetwork = SaveManager.Load(filePath);

            Assert.That(loadedNetwork.Capital.Id, Is.EqualTo(capital.Id));
            Assert.That(loadedNetwork.Cities.Count, Is.EqualTo(2));
            Assert.That(loadedNetwork.Connections.Count, Is.EqualTo(1));

            City loadedCity = loadedNetwork.GetCity(city.Id);

            Assert.That(loadedCity.Name, Is.EqualTo(city.Name));
            Assert.That(loadedCity.Population, Is.EqualTo(city.Population));
            Assert.That(loadedCity.Position, Is.EqualTo(city.Position));
            Assert.That(loadedCity.HasTransport(TransportType.Train), Is.True);

            Connection connection = loadedNetwork.Connections[0];

            Assert.That(connection.Id, Is.EqualTo(network.Connections[0].Id));
            Assert.That(connection.FirstCityId, Is.EqualTo(capital.Id));
            Assert.That(connection.SecondCityId, Is.EqualTo(city.Id));
            Assert.That(connection.TransportType, Is.EqualTo(TransportType.Train));
            Assert.That(connection.Distance, Is.EqualTo(5));
        }
        finally
        {
            File.Delete(filePath);
        }
    }
}