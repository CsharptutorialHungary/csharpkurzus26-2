using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;
using CICTrophyEvaluation.Core.Persistence;

namespace CICTrophyEvaluation.Tests;

[TestFixture]
public sealed class JsonTests
{
    private string _tempFilePath = null!;

    [SetUp]
    public void SetUp()
    {
        _tempFilePath = Path.Combine(Path.GetTempPath(), $"trophies_test_{Guid.NewGuid():N}.json");
    }

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_tempFilePath))
        {
            File.Delete(_tempFilePath);
        }
    }

    [Test]
    public void LoadAll_WhenFileDoesNotExist_ReturnsEmptyList()
    {
        var repo = new JsonTrophyRepository(_tempFilePath);

        Either<List<TrophyRecord>, Exception> result = repo.LoadAll();

        Assert.That(result.TryGetSuccess(out List<TrophyRecord>? records), Is.True);
        Assert.That(records, Is.Empty);
    }

    [Test]
    public void AddAndLoadAll_PersistsAndRestoresRecords()
    {
        var repo = new JsonTrophyRepository(_tempFilePath);
        var sample = new TrophyRecord(
            "Wild Boar",
            121.0,
            MedalTier.Gold,
            new DateTime(2026, 12, 7, 10, 0, 0),
            new Dictionary<string, double> { ["Left large tusk length"] = 22.0 });

        Assert.That(repo.Add(sample).TryGetSuccess(out _), Is.True);
        Assert.That(repo.LoadAll().TryGetSuccess(out List<TrophyRecord>? loaded), Is.True);

        Assert.That(loaded, Has.Count.EqualTo(1));
        Assert.That(loaded![0].Species, Is.EqualTo("Wild Boar"));
        Assert.That(loaded[0].Score, Is.EqualTo(121.0));
        Assert.That(loaded[0].Medal, Is.EqualTo(MedalTier.Gold));
    }

    [Test]
    public void LoadAll_WhenJsonIsCorrupted_ReturnsErrorAndDoesNotOverwriteOnAdd()
    {
        File.WriteAllText(_tempFilePath, "{ broken json [");
        var repo = new JsonTrophyRepository(_tempFilePath);

        Assert.That(repo.LoadAll().TryGetError(out Exception? loadErr), Is.True);
        Assert.That(loadErr, Is.Not.Null);

        var record = new TrophyRecord("Moufflon", 200.0, MedalTier.Silver, DateTime.Now, new Dictionary<string, double>());
        Assert.That(repo.Add(record).TryGetError(out _), Is.True);
        Assert.That(File.ReadAllText(_tempFilePath), Is.EqualTo("{ broken json ["));
    }
}