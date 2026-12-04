using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4
{
    public sealed class AlarmMonitor
    {
        private readonly IAlarmService _alarm;

        public AlarmMonitor(IAlarmService alarm)
        {
            _alarm = alarm;
        }

        public async Task RunAsync(IClock clock, CancellationToken cancellationToken)
        {
            try {
                while (!cancellationToken.IsCancellationRequested)
                {
                    if (_alarm.ShouldTrigger(clock.Now))
                    {
                        Console.WriteLine();
                        Console.WriteLine("********************************");
                        Console.WriteLine("***       ÉBRESZTŐ!          ***");
                        Console.WriteLine("********************************");
                        try
                        {
                            for (int i = 0; i < 5; i++)
                            {
                                Console.Beep(1000, 400);
                                await Task.Delay(150, cancellationToken);
                            }
                        }
                        catch (PlatformNotSupportedException)
                        {

                        }
                    }

                    await Task.Delay(200, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {

            }
        }
    }

}
