namespace WFTUPQ.Core.Abstractions;

public interface IOutputComparer
{
    bool AreEqual(string expected, string actual);
}
