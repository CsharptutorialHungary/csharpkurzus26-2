using CICTrophyEvaluation.Core.Models;
using CICTrophyEvaluation.Core.Queries;

namespace CICTrophyEvaluation.Tests;

[TestFixture]
public sealed class QueryTests
{
    private TrophyQueryService _service = null!;
    private List<TrophyRecord> _sampleRecords = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new TrophyQueryService();
        var empty = new Dictionary<string, double>();

        _sampleRecords =
        [
            new("Red Deer", 215.0, MedalTier.Gold, new DateTime(2026, 10, 1), empty),
            new("Red Deer", 175.0, MedalTier.Bronze, new DateTime(2026, 11, 1), empty),
            new("Roe Deer", 132.0, MedalTier.Gold, new DateTime(2026, 12, 1), empty),
            new("Wild Boar", 105.0, MedalTier.None, new DateTime(2026, 9, 1), empty)
        ];
    }

    [Test]
    public void Query_FiltersBySpeciesMedalAndMinScore()
    {
        var options = new TrophyQueryOptions(
            Species: "red",
            Medal: MedalTier.Gold,
            MinScore: 200.0);

        IReadOnlyList<TrophyRecord> results = _service.Query(_sampleRecords, options);

        Assert.That(results, Has.Count.EqualTo(1));
        Assert.That(results[0].Score, Is.EqualTo(215.0));
    }

    [Test]
    public void Query_SortsByScoreAscendingAndDateDescending()
    {
        IReadOnlyList<TrophyRecord> byScoreAsc = _service.Query(
            _sampleRecords,
            new TrophyQueryOptions(SortBy: TrophySortBy.ScoreAsc));

        Assert.That(byScoreAsc.Select(r => r.Score), Is.EqualTo([105.0, 132.0, 175.0, 215.0]));

        IReadOnlyList<TrophyRecord> byDateDesc = _service.Query(
            _sampleRecords,
            new TrophyQueryOptions(SortBy: TrophySortBy.DateDesc));

        Assert.That(byDateDesc[0].Species, Is.EqualTo("Roe Deer"));
    }

    [Test]
    public void CountBySpeciesAndGetHighestScoring_ReturnAccurateAggregates()
    {
        IReadOnlyDictionary<string, int> counts = _service.CountBySpecies(_sampleRecords);
        TrophyRecord? topRed = _service.GetHighestScoring(_sampleRecords, "Red Deer");

        Assert.That(counts["Red Deer"], Is.EqualTo(2));
        Assert.That(counts["Roe Deer"], Is.EqualTo(1));
        Assert.That(topRed?.Score, Is.EqualTo(215.0));
    }
}