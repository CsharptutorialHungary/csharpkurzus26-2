using System.Text.Json;
using CityDispatcher.Core.Objects;
using CityDispatcher.Core.Objects.Enums;

namespace CityDispatcher.Core;

public static class SaveManager
{
    private record CityData(
        Guid Id,
        string Name,
        int Population,
        Position Position,
        List<TransportType> SupportedTransportTypes
    );

    private record ConnectionData(
        Guid Id,
        Guid FirstCityId,
        Guid SecondCityId,
        TransportType TransportType
    );

    private record NetworkData(
        CityData Capital,
        List<CityData> Cities,
        List<ConnectionData> Connections
    );

    public static void Save(TransportNetwork network, string filePath)
    {
        string json = JsonSerializer.Serialize(network, JsonSerializerOptions.Web);

        File.WriteAllText(filePath, json);
    }

    public static TransportNetwork Load(string filePath)
    {
        string json = File.ReadAllText(filePath);

        NetworkData? data = JsonSerializer.Deserialize<NetworkData>(json, JsonSerializerOptions.Web);

        if (data == null)
            throw new JsonException("Invalid network data.");
        
        City capital = new City(data.Capital.Id, data.Capital.Name, data.Capital.Population, data.Capital.Position);
        TransportNetwork network = new TransportNetwork(capital);

        foreach (TransportType transportType in data.Capital.SupportedTransportTypes)
        {
            network.EnableTransport(capital.Id, transportType);
        }

        foreach (CityData cityData in data.Cities)
        {
            if (cityData.Id == capital.Id)
                continue;

            City city = new City(cityData.Id, cityData.Name, cityData.Population, cityData.Position);

            network.AddCity(city);

            foreach (TransportType transportType in cityData.SupportedTransportTypes)
            {
                network.EnableTransport(city.Id, transportType);
            }
        }

        foreach (ConnectionData connectionData in data.Connections)
        {
            network.AddConnection(
                connectionData.Id,
                connectionData.FirstCityId,
                connectionData.SecondCityId,
                connectionData.TransportType
            );
        }

        return network;
    }
}