using System.Text.RegularExpressions;

namespace GVENBH;

internal class CommanInterpreter
{
    private readonly ITransactionManager _transactionManagerRef;
    private readonly IDisplay _display;
    public bool Exit { get; private set; }
    private bool autoSave;

    public CommanInterpreter(ITransactionManager transactionManager, IDisplay display)
    {
        _transactionManagerRef = transactionManager;
        _display = display;
    }


    public void Run(string commandLine) 
    {
        try
        {
            commandLine = commandLine.Trim();
            //commandLine = Regex.Replace(commandLine, @"\s+", " ");
        }
        catch (NullReferenceException ex)
        {
            _display.DisplayError(ex);
        }
        catch (ArgumentNullException ex) {
            _display.DisplayError(ex);
        }
        if (string.IsNullOrWhiteSpace(commandLine))
        {
            return;
        }

        string[] inputTokens = commandLine.Split(" ", StringSplitOptions.RemoveEmptyEntries);//dont forget me bro
        
        if (inputTokens[0].ToLower() == "new" && inputTokens.Length == 4)
        {
            bool succes = true;
            try
            {
                _transactionManagerRef.MakeNew(inputTokens[1], inputTokens[2], inputTokens[3]);
            }
            catch (ArgumentException ex)
            {
                succes = false;
                _display.DisplayError(ex);
            }
            if (succes)
                _display.DisplayInfo("Successfully created : #newThingy");
        }

        if (inputTokens[0].ToLower() == "list" || inputTokens[0].ToLower().Equals("ls"))
        {
            var transactionList = _transactionManagerRef.GetTransactions(inputTokens);
            _display.DisplayResult(transactionList);
            
        }

        if (inputTokens[0].ToLower() == "summary")
        {
            var summaryResult = _transactionManagerRef.GetSummary(inputTokens);
            _display.DisplayResult(summaryResult);
        }

        if (inputTokens[0].ToLower()=="save")
        {
            _transactionManagerRef.Save();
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
            if (autoSave)
                _transactionManagerRef.Save();
            Exit = true;
        }
        if (inputTokens[0].ToLower() == "autosave")
        {
            autoSave = !autoSave;
            _display.DisplayInfo("AutoSave is " + (autoSave ? "en" : "dis") + "abled");
        }
        if (inputTokens[0].ToLower() == "delete")
        {
            if (int.TryParse(inputTokens[1], out int index) && (0 <= index) && index <_transactionManagerRef.GetCount())
                _transactionManagerRef.Delete(index);
            else
                _display.DisplayError(new Exception("Invalid index!"));
        }
    }
}