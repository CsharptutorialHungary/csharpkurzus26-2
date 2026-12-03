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
        else if (DateOnly.TryParse(date, out DateOnly dateOnly))
        {
            Date = dateOnly;
        }
        else 
        {
            throw new ArgumentException("Date is not valid!");
        }

        Title = title;

        if (Int32.TryParse(amountStr, out int amount))
        {
            Amount = amount;
        }
        else
        {
            throw new ArgumentException("Amount is not a number!");
        }
    }

    public override string ToString()
    {
        return  Date.ToString("o")+" "+Title+" "+Amount;
    }
}
