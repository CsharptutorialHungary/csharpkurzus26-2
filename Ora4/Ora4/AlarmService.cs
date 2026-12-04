using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ora4
{

    public class AlarmService : IAlarmService
    {
        public TimeSpan? AlarmTime { get; private set; }
        public bool IsEnabled { get; private set; }
        private DateOnly? _lastTriggeredDate;
        private readonly AlarmDataStore _store;
        public AlarmService(AlarmDataStore? store = null)
        {
            _store = store ?? new AlarmDataStore();
            AlarmData savedData = _store.Load();

            if (savedData.AlarmTime.HasValue && savedData.AlarmTime.Value >= TimeSpan.Zero &&
                savedData.AlarmTime.Value < TimeSpan.FromDays(1))
            {
                AlarmTime = savedData.AlarmTime;
                IsEnabled = savedData.IsEnabled;
            }
            else
            {
                AlarmTime = null;
                IsEnabled = false;
            }
        }
        public void SetAlarm(TimeSpan time)
        {
            if (time < TimeSpan.Zero || time >= TimeSpan.FromDays(1))
                throw new ArgumentOutOfRangeException(nameof(time));

            AlarmTime = time;
            _lastTriggeredDate = null;
            IsEnabled = true;
        }

        public void Enable()
        {
            if (AlarmTime is null)
                throw new InvalidOperationException("Előbb állíts be ébresztőt!");
            IsEnabled = true;
        }

        public void Disable() => IsEnabled = false;

        public bool ShouldTrigger(DateTime currentTime)
        {
            if (!IsEnabled || AlarmTime is null)
                return false;

            if (currentTime.TimeOfDay.Hours != AlarmTime.Value.Hours ||
                currentTime.TimeOfDay.Minutes != AlarmTime.Value.Minutes ||
                currentTime.TimeOfDay.Seconds != AlarmTime.Value.Seconds)
                return false;

            var today = DateOnly.FromDateTime(currentTime);
            if (_lastTriggeredDate == today)
                return false;

            _lastTriggeredDate = today;
            return true;
        }
    }

}
