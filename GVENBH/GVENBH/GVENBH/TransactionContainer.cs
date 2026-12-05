using GVENBH.Interfaces;

namespace GVENBH;

internal class TransactionContainer : ITransactionContainer
{
    readonly List<Transaction> _transactions = [];
    public int Count => _transactions.Count;

    public void Add(Transaction transaction)
    {
        _transactions.Add(transaction);
    }

    public void Delete(int index)
    {
        _transactions.RemoveAt(index);
    }

    public IReadOnlyCollection<Transaction> GetTransactions()
    {
        return _transactions.AsReadOnly();
    }

    public void Populate(IEnumerable<Transaction> transactions)
    {
        _transactions.Clear();
        _transactions.AddRange(transactions) ;
    }
}
