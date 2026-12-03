using System;
using System.Collections.Generic;
using System.Text;

namespace GVENBH;

internal interface IDisplay
{
    public void DisplayResult(IEnumerable<Transaction> transactions);
    public void DisplayResult(IEnumerable<SummaryItem> summaries);
    public void DisplayError(Exception ex);
    public void DisplayInfo(string info);
}

internal class DisplayCLI : IDisplay
{
    public void DisplayError(Exception ex)
    {
        Console.WriteLine($"\e[31m  Error: {ex.Message}\e[0m");
    }

    public void DisplayInfo(string info)
    {
        Console.WriteLine(info);
    }

    public void DisplayResult(IEnumerable<Transaction> transactions)
    {
        foreach (var (index, transaction) in transactions.Index())
        {
            Console.WriteLine(" "+(index + 1) + ": " + transaction.ToString());
        }
    }

    public void DisplayResult(IEnumerable<SummaryItem> summaries)
    {
        foreach (var item in summaries)
        {
            Console.WriteLine(" "+item.Key + ": " + item.Sum + "$");
        }
    }
}