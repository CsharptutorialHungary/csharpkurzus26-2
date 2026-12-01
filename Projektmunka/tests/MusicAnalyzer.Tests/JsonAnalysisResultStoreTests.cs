using System.Text.Json;
using MusicAnalyzer.Core.Models;
using MusicAnalyzer.Core.Services;

namespace MusicAnalyzer.Tests;

[TestFixture]
public class JsonAnalysisResultStoreTests
{
    private readonly JsonAnalysisResultStore _store = new();
    private string _folder = null!;
    private string _path = null!;

    [SetUp]
    public void CreateFolder()
    {
        _folder = Path.Combine(Path.GetTempPath(), "MusicAnalyzerTests", Guid.NewGuid().ToString());
        Directory.CreateDirectory(_folder);
        _path = Path.Combine(_folder, "analysis.json");
    }

    [TearDown]
    public void DeleteFolder() => Directory.Delete(_folder, recursive: true);

    [Test]
    public void WritesFileNameKeyedBpmAndKey()
    {
        string written = _store.Save(_folder, "track.mp3", new AnalysisResult(128, "8A"));

        Assert.That(written, Is.EqualTo(_path));
        using JsonDocument json = JsonDocument.Parse(File.ReadAllText(_path));
        JsonElement track = json.RootElement.GetProperty("track.mp3");
        Assert.That(track.GetProperty("bpm").GetDouble(), Is.EqualTo(128));
        Assert.That(track.GetProperty("key").GetString(), Is.EqualTo("8A"));
    }

    [Test]
    public void UndetectedValuesAreNull()
    {
        _store.Save(_folder, "noise.wav", new AnalysisResult(null, null));

        using JsonDocument json = JsonDocument.Parse(File.ReadAllText(_path));
        JsonElement entry = json.RootElement.GetProperty("noise.wav");
        Assert.That(entry.GetProperty("bpm").ValueKind, Is.EqualTo(JsonValueKind.Null));
        Assert.That(entry.GetProperty("key").ValueKind, Is.EqualTo(JsonValueKind.Null));
    }

    [Test]
    public void KeepsOtherFilesAndReplacesTheSameFile()
    {
        _store.Save(_folder, "a.mp3", new AnalysisResult(120, "8A"));
        _store.Save(_folder, "b.mp3", new AnalysisResult(140, "5B"));
        _store.Save(_folder, "A.MP3", new AnalysisResult(122, "9A"));

        Dictionary<string, AnalysisResult> results = JsonAnalysisResultStore.Load(_path);

        Assert.That(results, Has.Count.EqualTo(2));
        Assert.That(results["a.mp3"], Is.EqualTo(new AnalysisResult(122, "9A")));
        Assert.That(results["b.mp3"], Is.EqualTo(new AnalysisResult(140, "5B")));
    }

    [Test]
    public void AccentedFileNamesStayReadable()
    {
        _store.Save(_folder, "Zöld árvíztűrő.mp3", new AnalysisResult(100, "1A"));

        Assert.That(File.ReadAllText(_path), Does.Contain("Zöld árvíztűrő.mp3"));
    }

    [Test]
    public void CorruptFileIsBackedUpAndReplaced()
    {
        File.WriteAllText(_path, "{ not json");

        _store.Save(_folder, "a.mp3", new AnalysisResult(120, "8A"));

        Assert.That(File.ReadAllText(_path + ".bak"), Is.EqualTo("{ not json"));
        Assert.That(JsonAnalysisResultStore.Load(_path).Keys, Is.EqualTo(new[] { "a.mp3" }));
    }
}
