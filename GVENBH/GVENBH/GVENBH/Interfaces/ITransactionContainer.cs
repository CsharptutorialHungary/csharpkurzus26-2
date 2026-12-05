using System;
using System.Collections.Generic;
using System.Text;

namespace GVENBH.Interfaces;

internal interface ITransactionContainer
{
    int Count { get; }
    IReadOnlyCollection<Transaction> GetTransactions();
    void Add(Transaction transaction);
    void Populate(IEnumerable<Transaction> transactions);
    void Delete(int index);
}
