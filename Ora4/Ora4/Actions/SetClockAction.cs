using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4.Actions
{
    public sealed class SetClockAction : IMenuAction
    {
        private readonly IClock _clock;

        public SetClockAction(IClock clock) => _clock = clock;

        public string Title => "Pontos idő beállítása";

        public bool Execute()
        {
            TimeSpan? time = TimeInput.ReadTime("Add meg az új időt (ÓÓ:PP:MM): ");
            if (time.HasValue)
            {
                _clock.SetTime(time.Value);
                Console.WriteLine("Az óra sikeresen átállítva.");
            }

            Console.WriteLine("Nyomj Entert a folytatáshoz...");
            Console.ReadLine();
            return true;
        }
    }

}
