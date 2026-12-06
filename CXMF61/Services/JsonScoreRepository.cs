using System.Text.Json;
using CXMF61.Interfaces;
using CXMF61.Models;

namespace CXMF61.Services;

public class JsonScoreRepository : IScoreRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    private readonly string filePath;
    private readonly IUserInterface userInterface;

    public JsonScoreRepository(string filePath, IUserInterface userInterface)
    {
        this.filePath = filePath;
        this.userInterface = userInterface;
    }

    public List<ScoreEntry> LoadScores()
    {
        if (!File.Exists(filePath))
        {
            return new List<ScoreEntry>();
        }

        try
        {
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<ScoreEntry>>(json) ?? new List<ScoreEntry>();
        }
        catch (JsonException)
        {
            userInterface.ShowError("A mentett fájl sérült, üres eredménytáblával indulunk.");
        }
        catch (IOException exception)
        {
            userInterface.ShowError($"A fájl nem olvasható: {exception.Message}");
        }
        catch (UnauthorizedAccessException)
        {
            userInterface.ShowError("Nincs jogosultság a fájl olvasásához.");
        }

        return new List<ScoreEntry>();
    }

    public void SaveScores(IEnumerable<ScoreEntry> scores)
    {
        try
        {
            string json = JsonSerializer.Serialize(scores, SerializerOptions);
            File.WriteAllText(filePath, json);
        }
        catch (IOException exception)
        {
            userInterface.ShowError($"Az eredmények mentése nem sikerült: {exception.Message}");
        }
        catch (UnauthorizedAccessException)
        {
            userInterface.ShowError("Nincs jogosultság a fájl írásához.");
        }
    }
}
