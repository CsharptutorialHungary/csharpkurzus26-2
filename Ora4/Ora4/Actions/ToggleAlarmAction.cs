using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4.Actions
{
    public sealed class ToggleAlarmAction : IMenuAction
    {
        private readonly IAlarmService _alarm;

        public ToggleAlarmAction(IAlarmService alarm) => _alarm = alarm;

        public string Title => "Ébresztő be-/kikapcsolása";

        public bool Execute()
        {
            if (_alarm.AlarmTime is null)
            {
                Console.WriteLine("Még nincs beállítva ébresztő.");
            }
            else if (_alarm.IsEnabled)
            {
                _alarm.Disable();
                Console.WriteLine("Ébresztő kikapcsolva.");
            }
            else
            {
                _alarm.Enable();
                Console.WriteLine("Ébresztő bekapcsolva.");
            }

            Console.WriteLine("Nyomj Entert a folytatáshoz...");
            Console.ReadLine();
            return true;
        }
    }

}
