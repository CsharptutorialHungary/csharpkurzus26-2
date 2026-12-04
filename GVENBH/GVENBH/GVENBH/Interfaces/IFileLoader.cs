namespace GVENBH.Interfaces;

internal interface IFileLoader
{
    public IEnumerable<Transaction> Load(string filename = "mydata");
}
