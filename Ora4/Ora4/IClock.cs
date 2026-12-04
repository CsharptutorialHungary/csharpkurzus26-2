using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4
{
    public interface IClock
{
    DateTime Now { get; }
    void SetTime(TimeSpan time);
}

}
