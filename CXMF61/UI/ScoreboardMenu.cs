using CXMF61.Interfaces;
using CXMF61.Models;

namespace CXMF61.UI;

public class ScoreboardMenu
{
    private const int TopScoreCount = 10;

    private readonly IScoreboardService scoreboardService;
    private readonly IUserInterface userInterface;

    public ScoreboardMenu(IScoreboardService scoreboardService, IUserInterface userInterface)
    {
        this.scoreboardService = scoreboardService;
        this.userInterface = userInterface;
    }

    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            ShowMenuOptions();

            switch (userInterface.ReadNumber("Választás: "))
            {
                case 1: AddScore(); break;
                case 2: ShowTopScores(); break;
                case 3: ShowPlayerScores(); break;
                case 4: ShowPlayerStatistics(); break;
                case 5: RemoveScore(); break;
                case 0: isRunning = false; break;
                default: userInterface.ShowError("Ismeretlen menüpont."); break;
            }
        }
    }

    private void ShowMenuOptions()
    {
        userInterface.ShowMessage("\n=== Csillagvadász eredménytábla ===");
        userInterface.ShowMessage("1 - Új eredmény felvitele");
        userInterface.ShowMessage("2 - Toplista egy pályán");
        userInterface.ShowMessage("3 - Egy játékos eredményei");
        userInterface.ShowMessage("4 - Játékosstatisztika");
        userInterface.ShowMessage("5 - Eredmény törlése");
        userInterface.ShowMessage("0 - Kilépés");
    }

    private void AddScore()
    {
        string playerName = userInterface.ReadText("Játékos neve: ");
        string levelName = userInterface.ReadText("Pálya neve: ");
        int score = userInterface.ReadNumber("Pontszám: ");

        try
        {
            if (scoreboardService.AddScore(playerName, levelName, score))
            {
                userInterface.ShowMessage("Az eredmény mentve.");
            }
        }
        catch (ArgumentException exception)
        {
            userInterface.ShowError(exception.Message);
        }
    }

    private void ShowTopScores()
    {
        string levelName = userInterface.ReadText("Pálya neve: ");
        IReadOnlyList<ScoreEntry> topScores = scoreboardService.GetTopScores(levelName, TopScoreCount);

        ShowScoreList(topScores, "Ezen a pályán még nincs eredmény.");
    }

    private void ShowPlayerScores()
    {
        string playerName = userInterface.ReadText("Játékos neve: ");
        IReadOnlyList<ScoreEntry> playerScores = scoreboardService.GetScoresByPlayer(playerName);

        ShowScoreList(playerScores, "Ennek a játékosnak még nincs eredménye.");
    }

    private void ShowPlayerStatistics()
    {
        IReadOnlyList<PlayerStatistics> statistics = scoreboardService.GetPlayerStatistics();

        if (statistics.Count == 0)
        {
            userInterface.ShowMessage("Még nincs eredmény.");
            return;
        }

        foreach (PlayerStatistics playerStatistics in statistics)
        {
            userInterface.ShowMessage(
                $"{playerStatistics.PlayerName}: {playerStatistics.GamesPlayed} menet, " +
                $"legjobb: {playerStatistics.BestScore}, átlag: {playerStatistics.AverageScore:F1}");
        }
    }

    private void RemoveScore()
    {
        string playerName = userInterface.ReadText("Kinek az eredményét töröljük? ");
        IReadOnlyList<ScoreEntry> playerScores = scoreboardService.GetScoresByPlayer(playerName);

        if (!ShowScoreList(playerScores, "Ennek a játékosnak nincs törölhető eredménye."))
        {
            return;
        }

        int selectedNumber = userInterface.ReadNumber("A törlendő eredmény sorszáma: ");

        if (selectedNumber < 1 || selectedNumber > playerScores.Count)
        {
            userInterface.ShowError("Nincs ilyen sorszám.");
            return;
        }

        bool isRemoved = scoreboardService.RemoveScore(playerScores[selectedNumber - 1].Id);
        userInterface.ShowMessage(isRemoved ? "Az eredmény törölve." : "A törlés nem sikerült.");
    }

    // Igazat ad vissza, ha volt mit kiírni.
    private bool ShowScoreList(IReadOnlyList<ScoreEntry> scores, string emptyListMessage)
    {
        if (scores.Count == 0)
        {
            userInterface.ShowMessage(emptyListMessage);
            return false;
        }

        for (int index = 0; index < scores.Count; index++)
        {
            ScoreEntry entry = scores[index];
            userInterface.ShowMessage(
                $"{index + 1}. {entry.PlayerName} - {entry.LevelName}: {entry.Score} pont " +
                $"({entry.AchievedAt:yyyy.MM.dd HH:mm})");
        }

        return true;
    }
}
