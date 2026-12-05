using System;
using System.Collections.Generic;
using System.Text;

using GVENBH.Interfaces;

namespace GVENBH.Queries;

internal class Help : IOperation
{
    public Help()
    {

    }


    public void Do(ITransactionContainer container, string[] args, IDisplay display)
    {
        throw new NotImplementedException();
    }
}
