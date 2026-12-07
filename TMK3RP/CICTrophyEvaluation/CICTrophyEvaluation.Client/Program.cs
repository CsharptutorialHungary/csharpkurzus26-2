using CICTrophyEvaluation.Client;
using CICTrophyEvaluation.Client.Workflows;
using CICTrophyEvaluation.Core;

try
{
    var (evaluators, repository, queries) = TrophyEvaluatorFactory.Create();

    IEvaluationWorkflow evaluationWorkflow = new EvaluationWorkflow(evaluators, repository);
    ITrophyListWorkflow listWorkflow = new TrophyListWorkflow(repository, queries, evaluationWorkflow);

    var app = new ClientApp(evaluationWorkflow, listWorkflow);
    app.Run();
}
catch (Exception ex)
{
    ConsoleOutput.WriteError($"Fatal application error: {ex.Message}");
}