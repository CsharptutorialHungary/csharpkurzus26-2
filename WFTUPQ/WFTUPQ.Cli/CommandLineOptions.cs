namespace WFTUPQ.Cli;

internal sealed record CommandLineOptions(
    string? ProblemPath,
    string? TargetPath,
    string? OutputPath,
    string? BatchPath,
    bool ShowHelp)
{
    public const string Usage = """
        Usage:
          WFTUPQ.Cli --problem <path> --target <path> [--output <path>]
          WFTUPQ.Cli --problem <path> --batch <directory> [--output <path>]

        Options:
          -p, --problem <path>  Problem JSON file
          -t, --target <path>   Submission .csproj, .dll, or executable
          -b, --batch <path>    Directory containing one project per submission subdirectory
          -o, --output <path>   Write the report as JSON
          -h, --help            Show this help
        """;

    public static CommandLineOptions Parse(string[] args)
    {
        string? problem = null;
        string? target = null;
        string? output = null;
        string? batch = null;
        var showHelp = false;

        for (var index = 0; index < args.Length; index++)
        {
            var option = args[index];
            if (option is "-h" or "--help")
            {
                showHelp = true;
                continue;
            }

            if (option is not ("-p" or "--problem" or "-t" or "--target" or "-b" or "--batch" or "-o" or "--output"))
            {
                throw new ArgumentException($"Unknown option '{option}'.");
            }

            if (index + 1 >= args.Length || args[index + 1].StartsWith("-", StringComparison.Ordinal))
            {
                throw new ArgumentException($"Option '{option}' requires a value.");
            }

            var value = args[++index];
            switch (option)
            {
                case "-p":
                case "--problem":
                    SetOnce(ref problem, value, option);
                    break;
                case "-t":
                case "--target":
                    SetOnce(ref target, value, option);
                    break;
                case "-b":
                case "--batch":
                    SetOnce(ref batch, value, option);
                    break;
                case "-o":
                case "--output":
                    SetOnce(ref output, value, option);
                    break;
                default:
                    throw new ArgumentException($"Unknown option '{option}'.");
            }
        }

        if (showHelp)
        {
            return new CommandLineOptions(problem, target, output, batch, true);
        }

        if (string.IsNullOrWhiteSpace(problem))
        {
            throw new ArgumentException("The --problem option is required.");
        }

        if ((target is null) == (batch is null))
        {
            throw new ArgumentException("Specify exactly one of --target or --batch.");
        }

        return new CommandLineOptions(problem, target, output, batch, false);
    }

    private static void SetOnce(ref string? current, string value, string option)
    {
        if (current is not null)
        {
            throw new ArgumentException($"Option '{option}' may only be specified once.");
        }

        current = value;
    }
}
