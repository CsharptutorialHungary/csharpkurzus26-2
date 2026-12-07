namespace CityDispatcher.Client;

internal class Program
{
    static void Main(string[] args)
    {
        CommandHandler commandHandler = new CommandHandler();
        commandHandler.Run();
    }
}