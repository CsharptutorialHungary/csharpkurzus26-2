using System;
using System.Collections.Generic;
using System.Text;

namespace GVENBH.Interfaces;

internal interface IDisplay
{
    public void DisplayResult(IEnumerable<Transaction> transactions);
    public void DisplayResult(IEnumerable<SummaryItem> summaries);
    public void DisplayError(Exception ex);
    public void DisplayError(string ex);
    public void DisplayInfo(string info);
}
