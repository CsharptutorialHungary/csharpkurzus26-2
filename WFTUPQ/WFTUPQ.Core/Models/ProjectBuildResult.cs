namespace WFTUPQ.Core.Models;

public sealed record ProjectBuildResult(
    bool Succeeded,
    string? TargetPath,
    string StandardOutput,
    string StandardError);
