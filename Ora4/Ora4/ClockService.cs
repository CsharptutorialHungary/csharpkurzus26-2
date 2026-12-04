using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ora4
{
    public sealed class ClockService : IClock
    {
        private DateTime _startTime;
        private readonly Stopwatch _stopwatch = new();

        public ClockService()
        {
            _startTime = DateTime.Now;
            _stopwatch.Start();
        }

        public DateTime Now => _startTime.Add(_stopwatch.Elapsed);

        public void SetTime(TimeSpan time)
        {
            if (time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
                throw new ArgumentOutOfRangeException(nameof(time), "Az idő 00:00:00 és 23:59:59 közé essen.");

            _startTime = DateTime.Today.Add(time);
            _stopwatch.Restart();
        }
    }
}
