using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;

using NUnit.Framework;

namespace CityDispatcher.Test.Objects;

[TestFixture]
public class TransportNetworkTest
{
    [Test]
    public void AddCity_AddsValidCity()
    {
        City capital = new City("Budapest", 500, new Position(0, 0));
        City city = new City("Szeged", 100, new Position(4, 3));

        TransportNetwork network = new TransportNetwork(capital);

        network.AddCity(city);

        Assert.That(network.Cities.Count, Is.EqualTo(2));
        Assert.That(network.Cities, Does.Contain(city));
    }

    [TestCase(500)]
    [TestCase(501)]
    public void AddCity_RejectsPopulationNotBelowCapital(int population)
    {
        City capital = new City("Budapest", 500, new Position(0, 0));
        City city = new City("Szeged", population, new Position(4, 3));

        TransportNetwork network = new TransportNetwork(capital);

        Assert.Throws<ArgumentException>(() => network.AddCity(city));

        Assert.That(network.Cities.Count, Is.EqualTo(1));
    }
    [Test]
    public void AddConnection_AddsValidConnection()
    {
        City capital = new City("Budapest", 500, new Position(0, 0));
        City city = new City("Szeged", 100, new Position(4, 3));

        TransportNetwork network = new TransportNetwork(capital);
        
        network.AddCity(city);
        network.AddConnection(capital.Id, city.Id, TransportType.Bus);

        Assert.That(network.Connections.Count, Is.EqualTo(1));
    }
    [Test]
    public void AddConnection_RejectsDuplicateConnection()
    {
        City capital = new City("Budapest", 500, new Position(0, 0));
        City city = new City("Szeged", 100, new Position(4, 3));

        TransportNetwork network = new TransportNetwork(capital);
        
        network.AddCity(city);
        network.AddConnection(capital.Id, city.Id, TransportType.Bus);

        Assert.Throws<ArgumentException>(() => network.AddConnection(capital.Id, city.Id, TransportType.Bus));

        Assert.That(network.Connections.Count, Is.EqualTo(1));
    }
    [Test]
    public void AddConnection_RejectsUnsupportedTransport()
    {
        City capital = new City("Budapest", 500, new Position(0, 0));
        City city = new City("Szeged", 100, new Position(4, 3));

        TransportNetwork network = new TransportNetwork(capital);
        
        network.AddCity(city);
        network.EnableTransport(capital.Id, TransportType.Train);

        Assert.Throws<ArgumentException>(() => network.AddConnection(capital.Id, city.Id, TransportType.Train));

        Assert.That(network.Connections.Count, Is.EqualTo(0));
    }
    [Test]
    public void GetConnections_ReturnsConnectionsInBothDirections()
    {
        City capital = new City("Budapest", 500, new Position(0, 0));
        City city = new City("Szeged", 100, new Position(4, 3));

        TransportNetwork network = new TransportNetwork(capital);
        
        network.AddCity(city);
        network.AddConnection(capital.Id, city.Id, TransportType.Bus);

        Assert.That(network.GetConnections(capital.Id).Count, Is.EqualTo(1));
        Assert.That(network.GetConnections(city.Id).Count, Is.EqualTo(1));
    }
    [Test]
    public void GetConnections_ReturnsEmptyList()
    {
        City capital = new City("Budapest", 500, new Position(0, 0));
        City city = new City("Szeged", 100, new Position(4, 3));

        TransportNetwork network = new TransportNetwork(capital);
        
        network.AddCity(city);

        Assert.That(network.GetConnections(city.Id), Is.Empty);
    }
}