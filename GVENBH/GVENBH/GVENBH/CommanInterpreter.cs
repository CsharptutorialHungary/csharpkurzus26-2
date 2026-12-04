using System.Text.RegularExpressions;

using GVENBH.Commands;
using GVENBH.Interfaces;
using GVENBH.Queries;

namespace GVENBH;

internal class CommanInterpreter
{
    private readonly ITransactionContainer _transactionContainer;
    private readonly IDisplay _display;
    public bool Exit { get; private set; }
    private bool autoSave;

    public CommanInterpreter(ITransactionContainer container, IDisplay display)
    {
        _transactionContainer = container;
        _display = display;
    }


    public void Run(string commandLine) 
    {
        
        string[] inputTokens = commandLine.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        if(string.IsNullOrWhiteSpace(commandLine))
        {
            return;
        }

        
        if (inputTokens[0].ToLower() == "new" && inputTokens.Length == 4)
        {
            IModifier modifier = new Add();
            modifier.Do(_transactionContainer, inputTokens.Skip(1).ToArray());
        }

        if (inputTokens[0].ToLower() == "list" || inputTokens[0].ToLower().Equals("ls"))
        {
            IQuery query = new Query();
            
            query.Get(_transactionContainer, inputTokens.Skip(1).ToArray(), _display);            
        }
        

        if (inputTokens[0].ToLower() == "summary")
        {
            IQuery query = new Summary();
            query.Get(_transactionContainer, inputTokens.Skip(1).ToArray(), _display);
        }
        if (inputTokens[0].ToLower()=="help")
        {
            string helpMessage="new Date Title Amount\n" +
                "list [orderby what]\n" +
                "summary (Date or Title)\n" +
                "autosave  to toggle autosave on exit\n"+
                "save\n"+
                "exit";
            _display.DisplayInfo(helpMessage);
        }

        if (inputTokens[0].ToLower() == "exit") 
        {
            if (autoSave) ;
                //_transactionManagerRef.Save();
            Exit = true;
        }
        if (inputTokens[0].ToLower() == "autosave")
        {
            autoSave = !autoSave;
            _display.DisplayInfo("AutoSave is " + (autoSave ? "en" : "dis") + "abled");
        }
        
        if (inputTokens[0].ToLower() == "delete")
        {
            IModifier modifier = new Delete();
            try
            {
                modifier.Do(_transactionContainer, inputTokens.Skip(1).ToArray());
            }catch(ArgumentOutOfRangeException ex)
            {
                _display.DisplayError(ex);
            }
        }
        if (inputTokens[0].ToLower() == "load")
        {
            IModifier modifier = new FileLoader();
            modifier.Do(_transactionContainer, inputTokens.Skip(1).ToArray());
        }
        
        if (inputTokens[0].ToLower()=="save")
        {
            IModifier modifier = new FileSaver();
            modifier.Do(_transactionContainer, inputTokens.Skip(1).ToArray());
        }

        
    }
}