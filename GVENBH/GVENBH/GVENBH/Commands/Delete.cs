using GVENBH.Interfaces;

namespace GVENBH.Commands;

internal class Delete : IOperation
{
    public void Do(ITransactionContainer container, string[] args, IDisplay display) 
    {
        if (args.Length != 0)
            throw new ArgumentException("Give an index number!");
        if ( int.TryParse(args[0], out int index))
        {
            if (1 <= index && index <= container.Count)
                container.Delete(index - 1);
            else
                throw new ArgumentException($"Index must be between 1 and {container.Count}!");
        }
        else
            throw new ArgumentException("Provided index is not a number.");
    }

}