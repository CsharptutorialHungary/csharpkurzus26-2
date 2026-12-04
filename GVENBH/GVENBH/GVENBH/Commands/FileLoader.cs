using System.Text.Json;

using GVENBH.Interfaces;

namespace GVENBH.Commands;

internal class FileLoader : IFileLoader, IModifier
{
    public int ParameterCount => 1;

    public void Do(ITransactionContainer container, string[] args)
    {
        container.Populate(Load(args[0]));
    }

    public IEnumerable<Transaction> Load(string filename = "mydata")
    {
        filename += ".json";
        string text = File.ReadAllText(filename);

        List<Transaction>? data = JsonSerializer.Deserialize<List<Transaction>>(text);
        if (data != null)
        {
            return data;
        }
        return new List<Transaction>();
    }
}