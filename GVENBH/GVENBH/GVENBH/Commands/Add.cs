using System;
using System.Collections.Generic;
using System.Text;

using GVENBH.Interfaces;

namespace GVENBH.Commands;

internal class Add : IOperation
{
    public void Do(ITransactionContainer container, string[] args, IDisplay display)
    {
        
        if (args.Length < 3)
        {
            display.DisplayError("Not enough parameter, requires Date Title Amount");
        }
        DateOnly date;
        string title;
        int amount;
        if (args[0].ToLower().Equals("now"))
        {
            date = DateOnly.FromDateTime(DateTime.Now);
        }
        else
        {
            if (DateOnly.TryParse(args[0], out DateOnly dateOnly))
            {
                date = dateOnly;
            }
            else
            {
                display.DisplayError("Date is not valid!");
                display.DisplayInfo(" exceted format: yyyy-mm-dd or 'now' for current date");
                return;
            }
        }

        title = args[1];

        if (Int32.TryParse(args[2], out int amountTmp))
        {
            amount = amountTmp;
        }
        else
        {
            display.DisplayError("Amount is not a number!");
            return;
        }
        container.Add(new Transaction(date, title, amount));
    }
}
