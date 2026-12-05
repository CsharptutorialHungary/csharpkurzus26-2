namespace GVENBH.Interfaces;

internal interface IOperation
{
    void Do(ITransactionContainer container, string[] args, IDisplay display);
}
