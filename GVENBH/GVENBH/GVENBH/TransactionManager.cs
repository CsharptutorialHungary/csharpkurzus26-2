namespace GVENBH;

internal class TransactionManager : ITransactionManager
{
    private readonly ITransactionContainer _transactionContainer = new TransactionContainer();
    private readonly IFileHandler _fileHandler = new FileHandler();
    public IEnumerable<Transaction> GetTransactions(string[] args)
    {
        return _transactionContainer.GetTransactions(args);
    }
    public int GetCount() { return _transactionContainer.GetTransactions([]).Count(); }

    public void MakeNew(string date, string title, string amountStr)
    {
        _transactionContainer.Add(date, title, amountStr);
    }

    public void Save()
    {
        _fileHandler.Save(_transactionContainer.GetTransactions([]));
    }

    public void Load()
    {
        _transactionContainer.Populate( _fileHandler.Load() );
    }

    public IEnumerable<SummaryItem> GetSummary(string[] args)
    {
        return _transactionContainer.GetSummary(args);
    }

    public void Delete(int index)
    {
        _transactionContainer.Delete(index);
    }
}