using WFTUPQ.Core.Abstractions;
using WFTUPQ.Core.Models;

namespace WFTUPQ.Core.Services;

public sealed class DotnetProjectBuilder(IProcessRunner processRunner) : IProjectBuilder
{
    private const int BuildTimeoutMs = 120_000;

    public async Task<ProjectBuildResult> BuildAsync(
        string projectPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(projectPath);

        var fullProjectPath = Path.GetFullPath(projectPath);
        if (!File.Exists(fullProjectPath))
        {
            throw new FileNotFoundException($"Project file '{fullProjectPath}' was not found.", fullProjectPath);
        }

        var workingDirectory = Path.GetDirectoryName(fullProjectPath)
            ?? throw new InvalidOperationException($"Could not determine the directory for '{fullProjectPath}'.");
        var build = await processRunner.RunAsync(
            "dotnet",
            ["build", fullProjectPath, "-c", "Release", "--nologo"],
            string.Empty,
            BuildTimeoutMs,
            workingDirectory,
            cancellationToken);

        if (build.TimedOut)
        {
            return new ProjectBuildResult(false, null, build.StandardOutput, "Build timed out.");
        }

        if (build.ExitCode != 0)
        {
            return new ProjectBuildResult(false, null, build.StandardOutput, build.StandardError);
        }

        var target = await processRunner.RunAsync(
            "dotnet",
            ["msbuild", fullProjectPath, "-getProperty:TargetPath", "-property:Configuration=Release"],
            string.Empty,
            BuildTimeoutMs,
            workingDirectory,
            cancellationToken);

        if (target.TimedOut || target.ExitCode != 0)
        {
            return new ProjectBuildResult(false, null, build.StandardOutput, target.StandardError);
        }

        var targetPath = target.StandardOutput.Trim();
        if (string.IsNullOrWhiteSpace(targetPath) || !File.Exists(targetPath))
        {
            throw new InvalidOperationException(
                $"Build succeeded, but the output assembly could not be located. MSBuild returned '{targetPath}'.");
        }

        return new ProjectBuildResult(true, targetPath, build.StandardOutput, build.StandardError);
    }
}
