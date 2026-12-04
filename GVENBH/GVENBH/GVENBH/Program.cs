using System.Transactions;

namespace GVENBH;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        DateOnly currentDate;
        currentDate = DateOnly.FromDateTime(DateTime.Now);
        Console.WriteLine(currentDate.ToString("o"));

        //ITransactionManager transactionManager = new TransactionManager();
        CommanInterpreter interpreter = new(new TransactionContainer(), new DisplayCLI());

        
        //transactionManager.Load();

        Console.WriteLine("type 'help' for commands");
        while (!interpreter.Exit)
        {
            Console.Write("> ");
            string? inputLine = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(inputLine))
                continue;
            interpreter.Run(inputLine);
        }
    }
}
            
            

//TODO:  kivételek; további tagolás;  parancsok kiszervezése? összeszedni AI kérdéseket