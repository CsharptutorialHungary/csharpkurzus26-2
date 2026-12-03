using MusicAnalyzer.Cli;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Exceptions;

namespace MusicAnalyzer.Tests;

[TestFixture]
public class TokenizerTests
{
    [Test]
    public void MultipleSpacesAndTabsAreOneSeparator()
    {
        Assert.That(Tokenizer.Tokenize("  list \t  --sort    size  "), Is.EqualTo(new[] { "list", "--sort", "size" }));
    }

    [Test]
    public void QuotedArgumentKeepsSpacesAndBackslashes()
    {
        Assert.That(Tokenizer.Tokenize(@"open ""C:\My Music"""), Is.EqualTo(new[] { "open", @"C:\My Music" }));
    }

    [Test]
    public void EmptyQuotesGiveEmptyToken()
    {
        Assert.That(Tokenizer.Tokenize("open \"\""), Is.EqualTo(new[] { "open", "" }));
    }

    [TestCase("")]
    [TestCase("   ")]
    public void EmptyLineGivesNoTokens(string line)
    {
        Assert.That(Tokenizer.Tokenize(line), Is.Empty);
    }

    [Test]
    public void UnterminatedQuoteThrows()
    {
        Assert.Throws<CommandException>(() => Tokenizer.Tokenize("open \"C:\\My Music"));
    }
}
