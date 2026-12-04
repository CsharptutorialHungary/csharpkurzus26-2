using System;
using System.Collections.Generic;
using System.Text;

using GVENBH.Interfaces;

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GVENBH.Commands;

internal class Add : IModifier
{
    public int ParameterCount => 3;
    public void Do(ITransactionContainer container, string[] args)
    {
        DateOnly date;
        string title;
        int amount;
        if (args[0].ToLower().Equals("now"))
        {
            date = DateOnly.FromDateTime(DateTime.Now);
        }
        else if (DateOnly.TryParse(args[0], out DateOnly dateOnly))
        {
            date = dateOnly;
        }
        else
        {
            throw new ArgumentException("Date is not valid!");
        }

        title = args[1];

        if (Int32.TryParse(args[2], out int amountTmp))
        {
            amount = amountTmp;
        }
        else
        {
            throw new ArgumentException("Amount is not a number!");
        }
        container.Add(new Transaction(date, title, amount));
    }
}
