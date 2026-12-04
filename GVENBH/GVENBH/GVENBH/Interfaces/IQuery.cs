namespace GVENBH.Interfaces;

internal interface IQuery : IToken
{
    void Get(ITransactionContainer container, string[] args, IDisplay display);
}
