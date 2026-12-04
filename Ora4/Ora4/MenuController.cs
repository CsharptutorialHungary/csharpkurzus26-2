using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4
{
    public sealed class MenuController
    {
        private readonly IClock _clock;
        private readonly IAlarmService _alarm;
        private readonly IReadOnlyList<IMenuAction> _actions;

        public MenuController(IClock clock, IAlarmService alarm, IReadOnlyList<IMenuAction> actions)
        {
            _clock = clock;
            _alarm = alarm;
            _actions = actions
                .Where(action => !string.IsNullOrWhiteSpace(action.Title))
                .OrderBy(action => action.Title)
                .ToList(); 
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("========== KONZOLOS ÓRA ==========");
                Console.WriteLine($"Pontos idő: {_clock.Now:HH:mm:ss}");
                Console.WriteLine(_alarm.AlarmTime is null
                    ? "Ébresztő: nincs beállítva"
                    : $"Ébresztő: {_alarm.AlarmTime.Value:hh\\:mm\\:ss} ({(_alarm.IsEnabled ? "bekapcsolva" : "kikapcsolva")})");
                Console.WriteLine("----------------------------------");

                for (int i = 0; i < _actions.Count; i++)
                    Console.WriteLine($"{i + 1}. {_actions[i].Title}");

                Console.Write("\nVálasztás: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int choice) &&
                    choice >= 1 && choice <= _actions.Count)
                {
                    try
                    {
                        running = _actions[choice - 1].Execute();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Hiba: {ex.Message}");
                        Console.WriteLine("Nyomj Entert a folytatáshoz...");
                        Console.ReadLine();
                    }
                }
                else
                {
                    Console.WriteLine("Érvénytelen menüpont. Nyomj Entert...");
                    Console.ReadLine();
                }
            }
        }
    }

}
