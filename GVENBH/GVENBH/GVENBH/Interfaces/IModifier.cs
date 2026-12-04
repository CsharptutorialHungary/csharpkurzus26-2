using System.Transactions;

namespace GVENBH.Interfaces;
internal interface IModifier : IToken
{
    void Do(ITransactionContainer container, string[] args);
}
