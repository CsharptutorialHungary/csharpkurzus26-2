using System.Text.Json;

using GVENBH.Interfaces;

namespace GVENBH.Commands;

internal class FileSaver : IFileSaver, IModifier
{
    public int ParameterCount => 1;

    public void Do(ITransactionContainer container, string[] args)
    {

        Save(container, args.Length == 0 ? "mydata" : args[0] );
    }

    public void Save(ITransactionContainer data, string filename )
    {
        filename += ".json";
        string jsonString = JsonSerializer.Serialize(data.GetTransactions());
        File.WriteAllText(filename, jsonString);
    }
}
