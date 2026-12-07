using WFTUPQ.Core.Abstractions;

namespace WFTUPQ.Core.Services;

public sealed class NormalizedOutputComparer : IOutputComparer
{
    public bool AreEqual(string expected, string actual)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(actual);

        return Normalize(expected).Equals(Normalize(actual), StringComparison.Ordinal);
    }

    private static string Normalize(string value) =>
        value.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .TrimEnd();
}
