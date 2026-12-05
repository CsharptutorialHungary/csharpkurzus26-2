using System.Text.Json;

using GVENBH.Interfaces;

namespace GVENBH.Commands;

internal class FileLoader : IFileLoader, IModifier
{
    public int ParameterCount => 1;

    public void Do(ITransactionContainer container, string[] args)
    {
        container.Populate( Load( args.Length == 0 ? "mydata" : args[0] ));
    }

    public IEnumerable<Transaction> Load(string filename)
    {
        filename += ".json";
        string text = File.ReadAllText(filename);

        List<Transaction>? data = JsonSerializer.Deserialize<List<Transaction>>(text);
        return data != null ? data : new List<Transaction>();
    }
}