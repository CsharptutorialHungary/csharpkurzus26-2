using MusicAnalyzer.Core.Models;

namespace MusicAnalyzer.Core.Abstractions;

public interface IAnalysisResultStore
{
    string Save(string folder, string fileName, AnalysisResult result);
}
