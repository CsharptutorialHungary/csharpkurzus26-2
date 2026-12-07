using CICTrophyEvaluation.Core.Common;
using CICTrophyEvaluation.Core.Evaluators;
using CICTrophyEvaluation.Core.Models;

namespace CICTrophyEvaluation.Tests;

[TestFixture]
public sealed class EvaluatorTests
{
    [Test]
    public void RedDeerEvaluator_ValidMeasurements_CalculatesExpectedScoreAndMedal()
    {
        var evaluator = new RedDeerEvaluator();
        double[] inputs =
        [
            104, 106, // beam length -> avg 105 * 0.5 = 52.5
            12.0, 16.0, // brow tine -> 0.5 + 2.0 = 2.5
            14, 16, // bay tine -> avg 15 * 0.25 = 3.75
            20, 22, // middle tine -> avg 21 * 0.25 = 5.25
            24, 26, // burr -> avg 25 * 1.0 = 25.0
            15, 15, // lower circ -> sum 30.0
            14, 14, // upper circ -> sum 28.0
            6, 7, // tines -> sum 13.0
            8.5, // net weight -> 8.5 * 2.0 = 17.0
            78, // spread -> 78/105 = 74.28% -> 2.0 pts
            2, 2, 1, 6, // color, pearling, tips, crown -> 11.0
            1.0 // deductions -> -1.0
        ];

        Either<TrophyRecord, Exception> result = evaluator.Evaluate(inputs);

        Assert.That(result.TryGetSuccess(out TrophyRecord? record), Is.True);
        Assert.That(record!.Score, Is.EqualTo(189.0));
        Assert.That(record.Medal, Is.EqualTo(MedalTier.Bronze));
    }

    [Test]
    public void FallowDeerEvaluator_UpperCircumferenceExceeds130Percent_CapsAt130Percent()
    {
        var evaluator = new FallowDeerEvaluator();
        double[] inputs =
        [
            66, 68, // beam -> avg 67 * 0.5 = 33.5
            18, 18, // brow -> avg 18 * 0.25 = 4.5
            34, 36, // palm length -> avg 35 * 1.0 = 35.0
            14, 16, // palm width -> avg 15 * 1.5 = 22.5
            20, 20, // burr -> avg 20 * 1.0 = 20.0
            10, 10, // lower circ -> sum 20.0
            15, 15, // upper circ -> 15 > 13 (130% of 10), capped at 13 + 13 = 26.0
            3.10, // weight -> 3.10 * 2.0 + 2.0 bonus = 8.20
            55, // spread -> 55/67 = 82.09% -> -1.0 deduction
            2, 4, 2, // color, spellers, structure -> 8.0
            0, 0, 0, 0 // palm/edge/misc deductions -> 0
        ];

        Either<TrophyRecord, Exception> result = evaluator.Evaluate(inputs);

        Assert.That(result.TryGetSuccess(out TrophyRecord? record), Is.True);
        Assert.That(record!.Score, Is.EqualTo(176.7));
        Assert.That(record.Medal, Is.EqualTo(MedalTier.Silver));
    }

    [Test]
    public void RoeDeerEvaluator_ValidMeasurements_CalculatesExpectedGoldScore()
    {
        var evaluator = new RoeDeerEvaluator();
        double[] inputs =
        [
            24, 26, // beam -> avg 25 * 0.5 = 12.5
            12, // spread -> 12/25 = 48% -> 4.0 pts
            450, // weight -> 450 * 0.1 = 45.0
            180, // volume -> 180 * 0.3 = 54.0
            3, 3, 3, 2, 2, 2, // subjective -> 15.0
            0.5 // deduction -> -0.5
        ];

        Either<TrophyRecord, Exception> result = evaluator.Evaluate(inputs);

        Assert.That(result.TryGetSuccess(out TrophyRecord? record), Is.True);
        Assert.That(record!.Score, Is.EqualTo(130.0));
        Assert.That(record.Medal, Is.EqualTo(MedalTier.Gold));
    }

    [Test]
    public void MoufflonAndWildBoar_ValidMeasurements_CalculateExpectedScores()
    {
        var moufflon = new MoufflonEvaluator();
        double[] moufflonInputs = [80, 82, 24, 24, 23, 23, 19, 19, 50, 2, 2, 4, 1];
        Assert.That(moufflon.Evaluate(moufflonInputs).TryGetSuccess(out TrophyRecord? mRec), Is.True);
        Assert.That(mRec!.Score, Is.EqualTo(204.0));
        Assert.That(mRec.Medal, Is.EqualTo(MedalTier.Silver));

        var boar = new WildBoarEvaluator();
        double[] boarInputs = [22, 24, 26, 28, 7.0, 7.5, 1.5, 2.0, 1.0];
        Assert.That(boar.Evaluate(boarInputs).TryGetSuccess(out TrophyRecord? bRec), Is.True);
        Assert.That(bRec!.Score, Is.EqualTo(121.0));
        Assert.That(bRec.Medal, Is.EqualTo(MedalTier.Gold));
    }

    [Test]
    public void Evaluate_OutOfRangeOrWrongMetricCount_ReturnsError()
    {
        var evaluator = new WildBoarEvaluator();

        Either<TrophyRecord, Exception> wrongCount = evaluator.Evaluate([1, 2, 3]);
        Assert.That(wrongCount.TryGetError(out Exception? countEx), Is.True);
        Assert.That(countEx, Is.TypeOf<ArgumentException>());

        double[] negativeValue = [-5, 24, 26, 28, 7.0, 7.5, 1.5, 2.0, 1.0];
        Either<TrophyRecord, Exception> outOfRange = evaluator.Evaluate(negativeValue);
        Assert.That(outOfRange.TryGetError(out Exception? rangeEx), Is.True);
        Assert.That(rangeEx, Is.TypeOf<ArgumentOutOfRangeException>());
    }

    [TestCase("red_deer", "Red Deer")]
    [TestCase("RED", "Red Deer")]
    [TestCase("fallow deer", "European Fallow Deer")]
    [TestCase("roe", "Roe Deer")]
    [TestCase("moufflon", "Moufflon")]
    [TestCase("boar", "Wild Boar")]
    public void SpeciesEvaluatorProvider_DiscoversAndResolvesAliases(string alias, string expectedSpecies)
    {
        var provider = new SpeciesEvaluatorProvider();

        Assert.That(provider.AvailableEvaluators, Has.Count.EqualTo(5));
        Assert.That(provider.TryGetEvaluator(alias, out ITrophyEvaluator? evaluator), Is.True);
        Assert.That(evaluator!.SpeciesName, Is.EqualTo(expectedSpecies));
    }
}