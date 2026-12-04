using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4.Actions
{
    public sealed class ShowTimeAction : IMenuAction
    {
        private readonly IClock _clock;
        private readonly IAlarmService _alarm;

        public ShowTimeAction(IClock clock, IAlarmService alarm)
        {
            _clock = clock;
            _alarm = alarm;
        }

        public string Title => "Óra és ébresztő adatainak megtekintése";

        public bool Execute()
        {
            Console.WriteLine($"Jelenlegi idő: {_clock.Now:HH:mm:ss}");
            Console.WriteLine(_alarm.AlarmTime is null
                ? "Nincs beállított ébresztő."
                : $"Ébresztő: {_alarm.AlarmTime.Value:hh\\:mm\\:ss}, {(_alarm.IsEnabled ? "bekapcsolva" : "kikapcsolva")}.");
            Console.WriteLine("Nyomj Entert a visszalépéshez...");
            Console.ReadLine();
            return true;
        }
    }

}
