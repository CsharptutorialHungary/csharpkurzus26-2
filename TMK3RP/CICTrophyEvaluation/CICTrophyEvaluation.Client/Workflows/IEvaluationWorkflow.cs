namespace CICTrophyEvaluation.Client.Workflows;

internal interface IEvaluationWorkflow
{
    void Run(string? speciesName = null);
}