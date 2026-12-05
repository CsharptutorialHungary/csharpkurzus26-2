namespace GVENBH.Interfaces;

internal interface IOperationProvider
{
    IReadOnlyDictionary<string, IOperation> Operations { get; }
}
