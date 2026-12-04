using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4.Actions
{
    public sealed class SetAlarmAction : IMenuAction
    {
        private readonly IAlarmService _alarm;

        public SetAlarmAction(IAlarmService alarm) => _alarm = alarm;

        public string Title => "Ébresztő beállítása";

        public bool Execute()
        {
            TimeSpan? time = TimeInput.ReadTime("Add meg az ébresztés idejét (ÓÓ:PP:MM): ");
            if (time.HasValue)
            {
                _alarm.SetAlarm(time.Value);
                Console.WriteLine("Az ébresztő beállítva és bekapcsolva.");
            }

            Console.WriteLine("Nyomj Entert a folytatáshoz...");
            Console.ReadLine();
            return true;
        }
    }

}
