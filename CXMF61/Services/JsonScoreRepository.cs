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
            BackUpCorruptedFile();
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

    public bool SaveScores(IEnumerable<ScoreEntry> scores)
    {
        try
        {
            string json = JsonSerializer.Serialize(scores, SerializerOptions);
            File.WriteAllText(filePath, json);
            return true;
        }
        catch (IOException exception)
        {
            userInterface.ShowError($"Az eredmények mentése nem sikerült: {exception.Message}");
        }
        catch (UnauthorizedAccessException)
        {
            userInterface.ShowError("Nincs jogosultság a fájl írásához.");
        }

        return false;
    }

    // A sérült fájl másolatát megőrzi, mert az első mentés felülírná az eredetit.
    private void BackUpCorruptedFile()
    {
        string backupFilePath = filePath + ".bak";

        try
        {
            File.Copy(filePath, backupFilePath, overwrite: true);
            userInterface.ShowMessage($"A sérült fájl másolata: {backupFilePath}");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            userInterface.ShowError($"A sérült fájl másolata nem készült el: {exception.Message}");
        }
    }
}
