using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Core.Evaluators;

internal static class TrophyEvaluationHelper
{
    public static Either<TrophyRecord, Exception> BuildRecord(
        string speciesName,
        IReadOnlyList<MetricDefinition> metrics,
        IReadOnlyList<double> values,
        MedalThresholds thresholds,
        Func<IReadOnlyList<double>, double> scoreFormula)
    {
        if (values is null)
            return new ArgumentNullException(nameof(values));

        if (values.Count != metrics.Count)
            return new ArgumentException($"Expected {metrics.Count} measurements for {speciesName}, got {values.Count}.");

        var measurements = new Dictionary<string, double>(metrics.Count);

        for (int i = 0; i < metrics.Count; i++)
        {
            MetricDefinition m = metrics[i];
            double val = values[i];

            if (double.IsNaN(val) || double.IsInfinity(val) || val < m.Min || val > m.Max)
                return new ArgumentOutOfRangeException(m.Name, val, $"{m.Name} must be between {m.Min} and {m.Max} {m.Unit}.");

            measurements[m.Name] = val;
        }

        double score = Math.Round(scoreFormula(values), 2);
        return new TrophyRecord(speciesName, score, thresholds.DetermineTier(score), DateTime.Now, measurements);
    }
    public static double Average(double left, double right) => (left + right) / 2.0;
}