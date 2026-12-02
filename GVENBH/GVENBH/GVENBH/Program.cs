using System.Text.RegularExpressions;

namespace GVENBH;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        DateOnly currentDate;
        //DateOnly.TryParse("2000-10-23", out date);
        currentDate = DateOnly.FromDateTime(DateTime.Now);
        Console.WriteLine(currentDate.ToString("o"));

        ITransactionManager transactionManager = new TransactionManager();

        transactionManager.Load();

        while (true)
        {
            Console.Write("> ");
            string? commandLine = Console.ReadLine().Trim();
            commandLine = Regex.Replace(commandLine, @"\s+", " ");
            if (string.IsNullOrEmpty(commandLine))
            {
                continue;
            }

            string[] inputTokens = commandLine.Split(" ");
            Console.WriteLine(inputTokens.Length);
            if ( inputTokens[0].ToLower().Equals("new") && inputTokens.Length == 4)
            {
                transactionManager.MakeNew(inputTokens[1], inputTokens[2], inputTokens[3]);
            }

            if (inputTokens[0].ToLower().Equals("list") || inputTokens[0].ToLower().Equals("ls"))
            {
                var transactionList = transactionManager.GetTransactions(inputTokens);
                foreach (var (index, transaction) in transactionList.Index()) {
                    Console.WriteLine(index+1 + ": "+ transaction.ToString());
                }
            }

            if (inputTokens[0].ToLower() == "summary") 
            {
                var summaryResult = transactionManager.GetSummary(inputTokens);
                foreach (var item in summaryResult)
                {
                    Console.WriteLine(item.Key + ": " + item.Sum + "$");
                }
            }

            if (inputTokens[0].ToLower().Equals("save"))
            {
                transactionManager.Save();
            }

            if (inputTokens[0].ToLower().Equals("help")) {
                Console.WriteLine("new Date Title Amount\n" +
                    "list [orderby what]\n" +
                    "save\n");
            }
        }
    }
}
//TODO:  kivételek; további tagolás?;  parancsok kiszervezése?