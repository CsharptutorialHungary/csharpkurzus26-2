using System.Text.Json;
using System.Text.Json.Serialization;
using FoldNyilvantarto.Models;

namespace FoldNyilvantarto.Services;

public class FieldFileService
{
    private const string FileName = "fields.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        NumberHandling = JsonNumberHandling.Strict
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
        HashSet<int> ids = new();
        foreach (Field? field in deserializedFields)
        {
            if (field is null)
            {
                throw new InvalidDataException("A mentési fájl null földterületet tartalmaz.");
            }

            if (field.Id <= 0)
            {
                throw new InvalidDataException("A földterület azonosítójának pozitív egész számnak kell lennie.");
            }

            if (!ids.Add(field.Id))
            {
                throw new InvalidDataException($"Ismétlődő földterület-azonosító: {field.Id}.");
            }

            if (string.IsNullOrWhiteSpace(field.Name) ||
                string.IsNullOrWhiteSpace(field.CropType) ||
                string.IsNullOrWhiteSpace(field.Status))
            {
                throw new InvalidDataException("A földterület neve, növénye és állapota nem lehet üres.");
            }

            if (!double.IsFinite(field.AreaHectares) || field.AreaHectares <= 0)
            {
                throw new InvalidDataException("A földterület méretének pozitív, véges számnak kell lennie.");
            }

            if (!double.IsFinite(field.ExpectedYieldPerHectare) || field.ExpectedYieldPerHectare < 0)
            {
                throw new InvalidDataException("A várható hozamnak nem negatív, véges számnak kell lennie.");
            }

            fields.Add(field);
        }

        return fields;
    }
}
