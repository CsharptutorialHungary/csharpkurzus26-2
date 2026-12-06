using CXMF61.Models;

namespace CXMF61.Interfaces;

public interface IScoreRepository
{
    // Ha még nincs mentés, üres listát ad vissza.
    List<ScoreEntry> LoadScores();

    void SaveScores(IEnumerable<ScoreEntry> scores);
}
