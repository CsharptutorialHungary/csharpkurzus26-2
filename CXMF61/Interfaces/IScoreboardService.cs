using CXMF61.Models;

namespace CXMF61.Interfaces;

public interface IScoreboardService
{
    // Igaz, ha az eredmény felvétele és mentése sikerült.
    bool AddScore(string playerName, string levelName, int score);

    // Igaz, ha az eredmény törlése és a mentés sikerült.
    bool RemoveScore(Guid scoreId);

    IReadOnlyList<ScoreEntry> GetTopScores(string levelName, int maximumCount);

    IReadOnlyList<ScoreEntry> GetScoresByPlayer(string playerName);

    IReadOnlyList<PlayerStatistics> GetPlayerStatistics();
}
