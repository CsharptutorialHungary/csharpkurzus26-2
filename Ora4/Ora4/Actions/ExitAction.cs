using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4.Actions;

public sealed class ExitAction : IMenuAction
{
    public string Title => "Kilépés";

    public bool Execute()
    {
        Console.WriteLine("Kilépés...");
        return false;
    }
}
