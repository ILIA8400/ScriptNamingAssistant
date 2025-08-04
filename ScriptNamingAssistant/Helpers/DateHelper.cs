using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScriptNamingAssistant.Helpers
{
    public static class DateHelper
    {
        public static string ToPersianDate(string gregorianDate)
        {
            if (gregorianDate.Length != 8)
                throw new ArgumentException("Invalid date format. Expected yyyyMMdd");

            int year = int.Parse(gregorianDate.Substring(0, 4));
            int month = int.Parse(gregorianDate.Substring(4, 2));
            int day = int.Parse(gregorianDate.Substring(6, 2));

            DateTime date = new DateTime(year, month, day);
            PersianCalendar pc = new PersianCalendar();

            int pYear = pc.GetYear(date);
            int pMonth = pc.GetMonth(date);
            int pDay = pc.GetDayOfMonth(date);

            return $"{pYear:0000}{pMonth:00}{pDay:00}";
        }
    }

}
