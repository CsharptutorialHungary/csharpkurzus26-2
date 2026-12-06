using CXMF61.Interfaces;
using CXMF61.Models;

namespace CXMF61.Services;

public class ScoreboardService : IScoreboardService
{
    private readonly IScoreRepository scoreRepository;
    private readonly List<ScoreEntry> scores;

    public ScoreboardService(IScoreRepository scoreRepository)
    {
        this.scoreRepository = scoreRepository;
        scores = scoreRepository.LoadScores();
    }

    public void AddScore(string playerName, string levelName, int score)
    {
        if (string.IsNullOrWhiteSpace(playerName) || string.IsNullOrWhiteSpace(levelName))
        {
            throw new ArgumentException("A játékos és a pálya neve nem lehet üres.");
        }

        if (score < 0)
        {
            throw new ArgumentException("A pontszám nem lehet negatív.");
        }

        scores.Add(new ScoreEntry(Guid.NewGuid(), playerName.Trim(), levelName.Trim(), score, DateTime.Now));
        scoreRepository.SaveScores(scores);
    }

    public bool RemoveScore(Guid scoreId)
    {
        ScoreEntry? scoreToRemove = scores.FirstOrDefault(entry => entry.Id == scoreId);

        if (scoreToRemove is null)
        {
            return false;
        }

        scores.Remove(scoreToRemove);
        scoreRepository.SaveScores(scores);
        return true;
    }

    public IReadOnlyList<ScoreEntry> GetTopScores(string levelName, int maximumCount)
    {
        return scores
            .Where(entry => string.Equals(entry.LevelName, levelName, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(entry => entry.Score)
            .Take(maximumCount)
            .ToList();
    }

    public IReadOnlyList<ScoreEntry> GetScoresByPlayer(string playerName)
    {
        return scores
            .Where(entry => string.Equals(entry.PlayerName, playerName, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(entry => entry.AchievedAt)
            .ToList();
    }

    public IReadOnlyList<PlayerStatistics> GetPlayerStatistics()
    {
        return scores
            .GroupBy(entry => entry.PlayerName, StringComparer.OrdinalIgnoreCase)
            .Select(playerScores => new PlayerStatistics(
                playerScores.Key,
                playerScores.Count(),
                playerScores.Max(entry => entry.Score),
                playerScores.Average(entry => entry.Score)))
            .OrderByDescending(statistics => statistics.BestScore)
            .ToList();
    }
}
