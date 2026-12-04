namespace GVENBH.Interfaces;

internal interface ITokenProvider
{
    IReadOnlyDictionary<string, IQuery> Queries { get; }
    IReadOnlyDictionary<string, IModifier> Modifiers { get; }
}
