using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;


namespace GVENBH;

internal class Transaction
{
    
    public DateOnly Date { get; }
    public string Title { get; }
    public int Amount { get; }
    [JsonConstructor]
    public Transaction(DateOnly date, string title, int amount)
    {

        Date = date;
        Title = title;
        Amount = amount;
    }

    public Transaction(string date, string title, string amountStr)
    {
        if (date.Equals("now"))
        {
            Date = DateOnly.FromDateTime(DateTime.Now);
        }
        else
        {
            DateOnly.TryParse(date, out DateOnly dateOnly);
            Date = dateOnly;
        }

        Title = title;

        if (Int32.TryParse(amountStr, out int amount))
        {
            Amount = amount;
            Console.WriteLine("siker: " + this);

        }
        else
        {
            Console.WriteLine("String could not be parsed.");
        }
    }

    public override string ToString()
    {
        return  Date.ToString("o")+" "+Title+" "+Amount;
    }
}
