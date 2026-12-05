using CityDispatcher.Core.Objects;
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
}