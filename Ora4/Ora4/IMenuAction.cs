using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4
{
    public interface IMenuAction
    {
        string Title { get; }
        bool Execute(); // false esetén a menü leáll
    }

}
