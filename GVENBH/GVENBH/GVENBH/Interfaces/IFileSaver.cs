using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace GVENBH.Interfaces;

internal interface IFileSaver
{
    public void Save(ITransactionContainer data, string filename="mydata");
}
