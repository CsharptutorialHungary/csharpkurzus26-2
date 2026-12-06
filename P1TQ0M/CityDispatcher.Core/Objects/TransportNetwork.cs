using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Core.Objects;

public sealed class TransportNetwork
{
    private readonly Dictionary<Guid, City> _cities = new();
    private readonly List<Connection> _connections = new();
    public City Capital { get; }
    public IReadOnlyCollection<City> Cities => _cities.Values;
    public IReadOnlyList<Connection> Connections => _connections.AsReadOnly();

    public TransportNetwork(City capital)
    {
        ArgumentNullException.ThrowIfNull(capital);

        if (capital.Position != new Position(0, 0))
        {
            throw new ArgumentException(
                "The capital must be located at (0, 0).");
        }

        Capital = capital;
        _cities.Add(capital.Id, capital);
    }

    public void AddCity(City city)
    {
        if (city == null)
            throw new ArgumentNullException(nameof(city));

        if (city.Population >= Capital.Population)
            throw new ArgumentException("The city's population must be lower than the capital's population.");

        foreach (City existingCity in _cities.Values)
        {
            if (existingCity.Name == city.Name || existingCity.Position == city.Position)
                throw new ArgumentException("A city with this name or position already exists.");
        }

        foreach (TransportType transportType in city.SupportedTransportTypes)
        {
            if (!Capital.HasTransport(transportType))
                throw new ArgumentException("The capital does not support this transport type.");
        }

        _cities.Add(city.Id, city);
    }

    public City GetCity(Guid cityId)
    {
        if (!_cities.ContainsKey(cityId))
            throw new KeyNotFoundException("City not found.");

        return _cities[cityId];
    }

    public void AddConnection(Guid firstCityId, Guid secondCityId, TransportType transportType)
    {
        AddConnection(Guid.NewGuid(), firstCityId, secondCityId, transportType);
    }

    internal void AddConnection(Guid id, Guid firstCityId, Guid secondCityId, TransportType transportType)
    {
        City firstCity = GetCity(firstCityId);
        City secondCity = GetCity(secondCityId);

        if (!firstCity.HasTransport(transportType) || !secondCity.HasTransport(transportType))
            throw new ArgumentException("Both cities must support this transport type.");

        foreach (Connection existingConnection in _connections)
        {
            bool sameDirection = existingConnection.FirstCityId == firstCityId && existingConnection.SecondCityId == secondCityId;
            bool oppositeDirection = existingConnection.FirstCityId == secondCityId && existingConnection.SecondCityId == firstCityId;

            if ((sameDirection || oppositeDirection) && existingConnection.TransportType == transportType)
                throw new ArgumentException("This connection already exists.");
        }

        Connection connection = new Connection(id, firstCity, secondCity, transportType);

        _connections.Add(connection);
    }

    public IReadOnlyList<Connection> GetConnections(Guid cityId)
    {
        GetCity(cityId);

        return _connections.Where(connection => connection.FirstCityId == cityId || 
            connection.SecondCityId == cityId).ToList().AsReadOnly();
    }

    public IReadOnlyList<City> GetCitiesByPopulation()
    {
        return _cities.Values.OrderByDescending(city => city.Population).ToList().AsReadOnly();
    }

    public void EnableTransport(Guid cityId, TransportType transportType)
    {
        City city = GetCity(cityId);

        if (city.Id != Capital.Id && !Capital.HasTransport(transportType))
            throw new ArgumentException("The capital does not support this transport type.");

        city.AddTransport(transportType);
    }
}