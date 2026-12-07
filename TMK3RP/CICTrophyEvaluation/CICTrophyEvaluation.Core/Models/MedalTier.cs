using System.Text.Json.Serialization;

namespace CICTrophyEvaluation.Core.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum MedalTier
{
    None = 0,
    Bronze = 1,
    Silver = 2,
    Gold = 3
}