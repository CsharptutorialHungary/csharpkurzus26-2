using System.Text.Json;

using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Core.Persistence;

public sealed class JsonTrophyRepository : ITrophyRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public JsonTrophyRepository(string filePath = "trophies.json")
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));

        _filePath = filePath;
    }

    public Either<List<TrophyRecord>, Exception> LoadAll()
    {
        if (!File.Exists(_filePath))
        {
            return new List<TrophyRecord>();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<TrophyRecord>();
            }

            List<TrophyRecord>? records = JsonSerializer.Deserialize<List<TrophyRecord>>(json, _options);
            return records ?? new List<TrophyRecord>();
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return ex;
        }
    }

    public Either<TrophyRecord, Exception> Add(TrophyRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        Either<List<TrophyRecord>, Exception> loadResult = LoadAll();
        if (loadResult.TryGetError(out Exception? loadError))
        {
            return loadError;
        }

        loadResult.TryGetSuccess(out List<TrophyRecord>? records);
        records!.Add(record);

        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(records, _options);
            File.WriteAllText(_filePath, json);
            return record;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return ex;
        }
    }
}