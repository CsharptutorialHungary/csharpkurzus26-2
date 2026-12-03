using System;
using System.Collections.Generic;
using System.Text;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GVENBH;

internal interface ITransactionContainer
{
    public IEnumerable<Transaction> GetTransactions(string[] args);
    public void Add(string date, string subject, string amountStr);
    public void Populate(IEnumerable<Transaction> transactions);
    public IEnumerable<SummaryItem> GetSummary(string[] args);
    public void Delete(int index);
}
public record SummaryItem(string Key, int Sum);
internal class TransactionContainer : ITransactionContainer
{
    private List<Transaction> _transactions = new();
    public void Add(string date, string title, string amountStr)
    {
        _transactions.Add( new Transaction(date,  title,  amountStr));
    }

    public IEnumerable<Transaction> GetTransactions(string[] args)
    {// first arg==list
        if (args.Length <= 1)
            return _transactions.AsReadOnly();

        var returnTransactions = new List<Transaction>(_transactions);

        string orderByThis;

        if (args[1].ToLower() == "orderby" )
        {
            orderByThis = args[2];
            if (orderByThis.ToLower() == "date") { 
                if(args.Contains("desc"))
                    returnTransactions = returnTransactions.OrderByDescending(transaction => transaction.Date).ToList();
                else
                    returnTransactions = returnTransactions.OrderBy(transaction => transaction.Date).ToList();
            }
            else if (orderByThis.ToLower() == "title")
                if (args.Contains("desc"))
                    returnTransactions = returnTransactions.OrderByDescending(transaction => transaction.Title).ToList();
                else
                    returnTransactions = returnTransactions.OrderBy(transaction => transaction.Title).ToList();
            else if (orderByThis.ToLower() == "amount")
                if (args.Contains("desc"))
                    returnTransactions = returnTransactions.OrderByDescending(transaction => transaction.Amount).ToList();
                else
                    returnTransactions = returnTransactions.OrderBy(transaction => transaction.Amount).ToList();
        }




        return returnTransactions;
    }

    
    public IEnumerable<SummaryItem> GetSummary(string[] args)
    {
        var returnTransactions = new List<Transaction>(_transactions);

        if (args.Length > 1 && args[1].ToLower() == "date")
        {
            var res = returnTransactions.GroupBy(transaction => transaction.Date)
                .Select(group => new SummaryItem(group.Key.ToString("o"), group.Sum(trans => trans.Amount)) );
            return res;
        }
        else
        {
            var res = returnTransactions.GroupBy(transaction => transaction.Title)
                .Select(group => new SummaryItem(group.Key, group.Sum(trans => trans.Amount)));
            return res;
        }        
    }

    public void Populate(IEnumerable<Transaction> transactions)
    {
        _transactions = transactions.ToList();
    }

    public void Delete(int index)
    {
        _transactions.RemoveAt(index);
    }
}

