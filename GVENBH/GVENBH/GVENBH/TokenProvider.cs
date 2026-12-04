using GVENBH.Interfaces;

namespace GVENBH;

internal class TokenProvider : ITokenProvider
{
    public TokenProvider()
    {
        var types = typeof(IModifier).Assembly.DefinedTypes;

    }

    public IReadOnlyDictionary<string, IQuery> Queries => throw new NotImplementedException();

    public IReadOnlyDictionary<string, IModifier> Modifiers => throw new NotImplementedException();

    
}