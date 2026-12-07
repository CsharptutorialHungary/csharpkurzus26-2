using CICTrophyEvaluation.Client.Util;
using CICTrophyEvaluation.Core.Models;
using CICTrophyEvaluation.Core.Queries;

namespace CICTrophyEvaluation.Tests;

[TestFixture]
public sealed class ParserTests
{
    [Test]
    public void Parse_ValidFilterAndSortCommands_ReturnsExpectedRecords()
    {
        Assert.That(ListCommandParser.Parse("filter species red deer"),
            Is.EqualTo(new ListCommand.FilterSpecies("red deer")));

        Assert.That(ListCommandParser.Parse("filter medal gold"),
            Is.EqualTo(new ListCommand.FilterMedal(MedalTier.Gold)));

        Assert.That(ListCommandParser.Parse("filter min 185.5"),
            Is.EqualTo(new ListCommand.FilterMinScore(185.5)));

        Assert.That(ListCommandParser.Parse("filter clear"),
            Is.TypeOf<ListCommand.ClearFilters>());

        Assert.That(ListCommandParser.Parse("sort score asc"),
            Is.EqualTo(new ListCommand.Sort(TrophySortBy.ScoreAsc)));
    }

    [TestCase("unknown")]
    [TestCase("filter medal platinum")]
    [TestCase("filter min abc")]
    [TestCase("sort weight")]
    public void Parse_InvalidInputs_ReturnsInvalidCommand(string input)
    {
        ListCommand command = ListCommandParser.Parse(input);
        Assert.That(command, Is.TypeOf<ListCommand.Invalid>());
    }
}