namespace CXMF61.Models;

public record PlayerStatistics(
    string PlayerName,
    int GamesPlayed,
    int BestScore,
    double AverageScore);
