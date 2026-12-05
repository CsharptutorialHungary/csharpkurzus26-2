using GVENBH.Commands;
using GVENBH.Interfaces;
using GVENBH.Queries;

namespace GVENBH;

internal class OperationsProvider : IOperationProvider
{
    //TODO: reflection
    public IReadOnlyDictionary<string, IOperation> Operations => new Dictionary<string, IOperation>{
        {"add", new Add()},
        {"delete", new Delete()},
        {"save", new FileSaver()},
        {"load", new FileLoader()},
        {"list", new Listing()},
        {"help", new Help()},
        {"summary", new Summary()}
    };
}