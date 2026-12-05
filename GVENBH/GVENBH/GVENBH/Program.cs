using System.Transactions;

namespace GVENBH;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!\n ..no sorry, Hello Simple Transaction Manager!");
        DateOnly currentDate;
        currentDate = DateOnly.FromDateTime(DateTime.Now);
        Console.WriteLine(currentDate.ToString("o"));

        CommanInterpreter interpreter = new(new TransactionContainer(), new OperationsProvider(), new DisplayCLI());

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
//TODO:  Providerben és Helpben reflection használat, 