using GVENBH.Interfaces;

namespace GVENBH.Queries;

internal class Query : IQuery
{
    public int ParameterCount => 3;//order bywhat desc -> orderby különvétel
    public void Get(ITransactionContainer container, string[] args, IDisplay display)
    {
        if (args.Length == 0)
        {
            display.DisplayResult(container.GetTransactions());
            return;
        }

        var returnTransactions = container.GetTransactions();

        string orderByThis;

        if (args[1].ToLower() == "orderby")
        {
            orderByThis = args[2];
            if (orderByThis.ToLower() == "date")
            {
                if (args.Contains("desc"))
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
        display.DisplayResult(returnTransactions);
    }
    
}
