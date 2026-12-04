using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4
{
    public interface IAlarmService
    {
        TimeSpan? AlarmTime { get; }
        bool IsEnabled { get; }
        void SetAlarm(TimeSpan time);
        void Enable();
        void Disable();
        bool ShouldTrigger(DateTime currentTime);
    }
}
