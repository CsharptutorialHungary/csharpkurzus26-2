using System.Text;
using MusicAnalyzer.Core;
using MusicAnalyzer.Core.Exceptions;

namespace MusicAnalyzer.Cli;

public static class Tokenizer
{
    public static List<string> Tokenize(string line)
    {
        var tokens = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;
        bool tokenStarted = false;

        foreach (char c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                tokenStarted = true;
            }
            else if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (tokenStarted)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                    tokenStarted = false;
                }
            }
            else
            {
                current.Append(c);
                tokenStarted = true;
            }
        }

        if (inQuotes)
        {
            throw new CommandException("Missing closing quote (\").");
        }

        if (tokenStarted)
        {
            tokens.Add(current.ToString());
        }

        return tokens;
    }
}
