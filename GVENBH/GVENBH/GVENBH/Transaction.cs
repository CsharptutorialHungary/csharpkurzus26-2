using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json.Serialization;


namespace GVENBH;

internal record Transaction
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

    public override string ToString()
    {
        return  Date.ToString("o")+" "+Title+" "+Amount;
    }
}
