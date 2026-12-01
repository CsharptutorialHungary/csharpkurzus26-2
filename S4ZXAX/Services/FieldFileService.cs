using System.Text.Json;
using FoldNyilvantarto.Models;

namespace FoldNyilvantarto.Services;

public class FieldFileService
{
    private const string FileName = "fields.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public string FilePath => Path.GetFullPath(FileName);

    public void SaveFields(IEnumerable<Field> fields)
    {
        string json = JsonSerializer.Serialize(fields, JsonOptions);
        File.WriteAllText(FilePath, json);
    }

    public List<Field> LoadFields()
    {
        if (!File.Exists(FilePath))
        {
            throw new FileNotFoundException("A mentési fájl nem található.", FilePath);
        }

        string json = File.ReadAllText(FilePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidDataException("A mentési fájl üres.");
        }

        List<Field?>? deserializedFields = JsonSerializer.Deserialize<List<Field?>>(json);
        if (deserializedFields is null)
        {
            throw new InvalidDataException("A mentési fájl nem tartalmaz földterület-listát.");
        }

        List<Field> fields = new(deserializedFields.Count);
        foreach (Field? field in deserializedFields)
        {
            if (field is null)
            {
                throw new InvalidDataException("A mentési fájl null földterületet tartalmaz.");
            }

            fields.Add(field);
        }

        return fields;
    }
}
