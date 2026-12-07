using Microsoft.Extensions.DependencyInjection;
using WFTUPQ.Core.Abstractions;
using WFTUPQ.Core.Services;

namespace WFTUPQ.Core;

public static class DependencyInjection
{
    public static IServiceCollection AddJudgeCore(this IServiceCollection services)
    {
        services.AddSingleton<IProblemLoader, JsonProblemLoader>();
        services.AddSingleton<IProjectBuilder, DotnetProjectBuilder>();
        services.AddSingleton<IProcessRunner, SystemProcessRunner>();
        services.AddSingleton<IOutputComparer, NormalizedOutputComparer>();
        services.AddScoped<IJudgeService, JudgeService>();
        return services;
    }
}
