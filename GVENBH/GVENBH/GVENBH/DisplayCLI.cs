using GVENBH.Interfaces;

namespace GVENBH;

internal class DisplayCLI : IDisplay
{
    public void DisplayError(Exception ex)
    {
        DisplayError(ex.Message);
    }
    public void DisplayError(string ex)
    {
        Console.WriteLine($"\e[31m  Error: {ex}\e[0m");
    }

    public void DisplayInfo(string info)
    {
        Console.WriteLine($"\e[94m  ! {info}\e[0m");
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