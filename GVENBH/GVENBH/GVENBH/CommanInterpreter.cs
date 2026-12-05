using System.Text.Json;
using System.Text.RegularExpressions;

using GVENBH.Commands;
using GVENBH.Interfaces;
using GVENBH.Queries;

namespace GVENBH;

internal class CommanInterpreter
{
    private readonly ITransactionContainer _transactionContainer;
    private readonly ITokenProvider _tokenProvider;
    private readonly IDisplay _display;
    public bool Exit { get; private set; }
    private bool autoSave;

    public CommanInterpreter(ITransactionContainer container, ITokenProvider tokenProvider, IDisplay display)
    {
        _transactionContainer = container;
        _tokenProvider = tokenProvider;
        _display = display;
    }


    public void Run(string inputLine) 
    {
        string[] inputTokens = inputLine.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        string command = inputTokens[0].ToLower();
        string[] args = [.. inputTokens.Skip(1)];

        try
        {

            if (_tokenProvider.Queries.TryGetValue(command, out IQuery? querY))
            {
                querY.Get(_transactionContainer, args, _display);
            }
            else if (_tokenProvider.Modifiers.TryGetValue(command, out IModifier? modifier1))
            {
                modifier1.Do(_transactionContainer, args);
            }


            else if (inputTokens[0].ToLower() == "help")
            {
                string helpMessage = "add Date Title Amount\n" +
                    "list [orderby what]\n" +
                    "summary (Date or Title)\n" +
                    "autosave  to toggle autosave on exit\n" +
                    "save\n" +
                    "exit";
                _display.DisplayInfo(helpMessage);
            }

            else if (command == "exit")
            {
                if (autoSave)
                {
                    if (_tokenProvider.Modifiers.TryGetValue("save", out IModifier? modifier2))
                    {
                        modifier2.Do(_transactionContainer, args);
                    }
                }
                Exit = true;
            }
            else if (command == "autosave")
            {
                autoSave = !autoSave;
                _display.DisplayInfo("AutoSave is " + (autoSave ? "en" : "dis") + "abled");
            }
            else
            {
                Console.WriteLine("No idea bro...");
            }
        }
        catch (Exception ex) when (ex is ArgumentOutOfRangeException or FileNotFoundException 
                                    or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            _display.DisplayError(ex);
        }    
    }
}