using GVENBH.Interfaces;

namespace GVENBH.Queries;

internal class Listing : IOperation
{
    public void Do(ITransactionContainer container, string[] args, IDisplay display)
    {
        if (container.Count == 0)
            display.DisplayInfo("your list is empty");
        if (args.Length == 0)
        {
            display.DisplayResult(container.GetTransactions());
            return;
        }
        if (args.Length == 1)
        {
            display.DisplayError(new Exception("Not enough parameter!"));
            return;
        }
        

        string orderByThis = args[1].ToLower();
        if(args[0].ToLower() != "orderby" || ! new[] {"date", "title", "amount" }.Contains(orderByThis))
        {
            display.DisplayError(new Exception("Not recognized parameter! you can only order by on of \"date\" or \"title\" or \"amount\""));
            return;
        }

        bool isDesc = args.Contains("desc");

        IEnumerable<Transaction> returnTransactions = container.GetTransactions();
        // === AI által létrehozva ===
        returnTransactions = (orderByThis switch 
        {
            "date" => returnTransactions.OrderBy(t => t.Date, isDesc),
            "title" => returnTransactions.OrderBy(t => t.Title, isDesc),
            "amount" => returnTransactions.OrderBy(t => t.Amount, isDesc),
            _ => returnTransactions.AsEnumerable()
        }).ToList();
        // ===       ===         ===

        display.DisplayResult(returnTransactions);
    }
    
}
