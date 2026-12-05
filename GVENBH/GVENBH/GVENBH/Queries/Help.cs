using System;
using System.Collections.Generic;
using System.Text;

using GVENBH.Interfaces;

namespace GVENBH.Queries;

internal class Help : IOperation
{
    public void Do(ITransactionContainer container, string[] args, IDisplay display)
    {
        string helpMessage = "Avaliable commands and usage:\n" +
                "add Date Title Amount\n" +
                "list [orderby what]\n" +
                "summary (Date or Title)\n" +
                "delete index\n" +
                "autosave  to toggle autosave on exit\n" +
                "save Filename\n" +
                "load Filename\n" +
                "exit";
        display.DisplayInfo(helpMessage);
    }
}
