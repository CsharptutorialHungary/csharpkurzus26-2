using CXMF61.Models;

namespace CXMF61.Interfaces;

public interface IScoreboardService
{
    void AddScore(string playerName, string levelName, int score);

    // Hamis, ha nincs ilyen azonosítójú eredmény.
    bool RemoveScore(Guid scoreId);

    IReadOnlyList<ScoreEntry> GetTopScores(string levelName, int maximumCount);

    IReadOnlyList<ScoreEntry> GetScoresByPlayer(string playerName);

    IReadOnlyList<PlayerStatistics> GetPlayerStatistics();
}
