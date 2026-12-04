using GVENBH.Interfaces;

namespace GVENBH.Commands;

internal class Delete : IModifier
{
    public int ParameterCount => 1;
    public void Do(ITransactionContainer container, string[] args)
    {
        Console.WriteLine(nameof(args));
        if (int.TryParse(args[0], out int index) && 0 <= index && index < container.Count)
            container.Delete(index);
        else
            throw new ArgumentOutOfRangeException("0 és getCount köztit!");
    }

}