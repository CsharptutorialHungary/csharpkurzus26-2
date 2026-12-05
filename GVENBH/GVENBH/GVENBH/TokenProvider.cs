using GVENBH.Commands;
using GVENBH.Interfaces;
using GVENBH.Queries;

namespace GVENBH;

internal class TokenProvider : ITokenProvider
{
    public TokenProvider()
    {
        var types = typeof(IModifier).Assembly.DefinedTypes;

    }

    public IReadOnlyDictionary<string, IQuery> Queries => new Dictionary<string, IQuery>{
        {"list", new Query()},
        {"summary", new Summary()}
    };

    public IReadOnlyDictionary<string, IModifier> Modifiers => new Dictionary<string, IModifier>{
        {"add", new Add()},
        {"delete", new Delete()},
        {"save", new FileSaver()},
        {"load", new FileLoader()}
    };


}