using WFTUPQ.Core.Models;

namespace WFTUPQ.Core.Abstractions;

public interface IProblemLoader
{
    Task<ProblemDefinition> LoadAsync(string path, CancellationToken cancellationToken = default);
}
