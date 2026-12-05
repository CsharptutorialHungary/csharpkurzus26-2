using System;
using System.Collections.Generic;
using System.Text;

using GVENBH.Interfaces;

//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace GVENBH.Commands;

internal class Add : IModifier
{
    public int ParameterCount => 3;
    public void Do(ITransactionContainer container, string[] args)
    {
        if (args.Length < 3)
        {
            throw new ArgumentException("Not enough parameter, requires Date Title Amount");
        }
        DateOnly date;
        string title;
        int amount;
        date = args[0].ToLower().Equals("now")
            ? DateOnly.FromDateTime(DateTime.Now)
            : DateOnly.TryParse(args[0], out DateOnly dateOnly) ? dateOnly : throw new ArgumentException("Date is not valid!");

        title = args[1];

        amount = Int32.TryParse(args[2], out int amountTmp) ? amountTmp : throw new ArgumentException("Amount is not a number!");
        container.Add(new Transaction(date, title, amount));
    }
}
