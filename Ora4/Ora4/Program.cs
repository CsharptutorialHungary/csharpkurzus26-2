using Ora4;
using Ora4.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

IClock clock = new ClockService();
IAlarmService alarm = new AlarmService();

var actions = new List<IMenuAction>
{
    new ShowTimeAction(clock, alarm),
    new SetClockAction(clock),
    new SetAlarmAction(alarm),
    new ToggleAlarmAction(alarm),
    new ExitAction()
};

var monitor = new AlarmMonitor(alarm);
using var cancellation = new CancellationTokenSource();

Task monitorTask = monitor.RunAsync(clock, cancellation.Token);

var menu = new MenuController(clock, alarm, actions);
menu.Run();

cancellation.Cancel();
await monitorTask;
