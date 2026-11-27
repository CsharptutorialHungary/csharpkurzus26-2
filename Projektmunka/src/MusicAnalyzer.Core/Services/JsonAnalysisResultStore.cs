using System.Text.Encodings.Web;
using System.Text.Json;
using MusicAnalyzer.Core.Abstractions;
using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Core.Services;

public class JsonAnalysisResultStore : IAnalysisResultStore
{
    public const string FileName = "analysis.json";

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,  
    };

    private readonly Lock _gate = new();

    public static string PathFor(string folder) => Path.Combine(folder, FileName);

    public string Save(string folder, string fileName, AnalysisResult result)
    {
        string path = PathFor(folder);

        lock (_gate)
        {
            Dictionary<string, AnalysisResult> results = Load(path);
            results[fileName] = result;
            
            string temporary = path + ".tmp";
            File.WriteAllText(temporary, JsonSerializer.Serialize(results, Options));
            File.Move(temporary, path, overwrite: true);
        }

        return path;
    }

    public static Dictionary<string, AnalysisResult> Load(string path)
    {
        var empty = new Dictionary<string, AnalysisResult>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(path))
        {
            return empty;
        }

        try
        {
            Dictionary<string, AnalysisResult>? results =
                JsonSerializer.Deserialize<Dictionary<string, AnalysisResult>>(File.ReadAllText(path), Options);

            return results is null ? empty : new(results, StringComparer.OrdinalIgnoreCase);
        }
        catch (JsonException)
        {
            File.Move(path, path + ".bak", overwrite: true);
            return empty;
        }
    }
}
