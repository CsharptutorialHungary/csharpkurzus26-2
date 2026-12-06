namespace CXMF61.Models;

public record ScoreEntry(
    Guid Id,
    string PlayerName,
    string LevelName,
    int Score,
    DateTime AchievedAt);
