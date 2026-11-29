using System;
using System.Collections.Generic;
using System.Text;

namespace SleepAndMoodTracker.Core;

public interface IDailyLogManager
{
    Either<DailyLog, Exception> AddDailyLog(string dateInput, string sleepInput, string moodInput, string note);

    Either<DailyLog, Exception> DeleteDailyLog(string dateInput);
    IReadOnlyList<DailyLog> GetAllLogs();
    IEnumerable<DailyLog> GetBadSleepDays();
    double GetAverageMood();
    DailyLog? GetBestDay();
    Dictionary<SleepCategory,double> GetAvarageMoodBySleepCategory();


}
