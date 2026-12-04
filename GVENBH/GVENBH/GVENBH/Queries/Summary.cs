using GVENBH.Interfaces;

namespace GVENBH.Queries;

internal class Summary : IQuery
{
    public int ParameterCount => 1;
    public void Get(ITransactionContainer container, string[] args, IDisplay display)
    {
        var returnTransactions = container.GetTransactions();

        if ( args[0].ToLower() == "date")
        {
            var res = returnTransactions.GroupBy(transaction => transaction.Date)
                .Select(group => new SummaryItem(group.Key.ToString("o"), group.Sum(trans => trans.Amount)));
            display.DisplayResult(res);
        }
        else if (args[0].ToLower() == "title")
        {
            var res = returnTransactions.GroupBy(transaction => transaction.Title)
                .Select(group => new SummaryItem(group.Key, group.Sum(trans => trans.Amount)));
            display.DisplayResult(res);
        }
        Console.WriteLine("rossz paraméter");
    }
}
