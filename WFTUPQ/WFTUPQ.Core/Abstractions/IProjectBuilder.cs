using WFTUPQ.Core.Models;

namespace WFTUPQ.Core.Abstractions;

public interface IProjectBuilder
{
    Task<ProjectBuildResult> BuildAsync(string projectPath, CancellationToken cancellationToken = default);
}
