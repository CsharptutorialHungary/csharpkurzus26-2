using WFTUPQ.Core.Models;

namespace WFTUPQ.Core.Abstractions;

public interface IJudgeService
{
    Task<SubmissionReport> EvaluateAsync(
        string problemPath,
        string targetPath,
        CancellationToken cancellationToken = default);
}
