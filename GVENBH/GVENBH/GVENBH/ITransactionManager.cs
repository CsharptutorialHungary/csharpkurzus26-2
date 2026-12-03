using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace GVENBH;

internal interface ITransactionManager
{
    public void MakeNew(string date, string subject, string amountStr);
    public IEnumerable<Transaction> GetTransactions(string[] args);
    public int GetCount();
    public void Save();
    public void Load();
    public IEnumerable<SummaryItem> GetSummary(string[] args);
    public void Delete(int index);
}
