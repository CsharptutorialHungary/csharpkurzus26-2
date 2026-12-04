using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ora4
{
    public static class TimeInput
    {
        public static TimeSpan? ReadTime(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (TimeSpan.TryParseExact(input, @"hh\:mm\:ss",
                    CultureInfo.InvariantCulture, out TimeSpan time) &&
                time >= TimeSpan.Zero && time < TimeSpan.FromDays(1))
                return time;

            Console.WriteLine("Hibás formátum! Használat: ÓÓ:PP:MM (például 08:35:12).");
            return null;
        }
    }

}
