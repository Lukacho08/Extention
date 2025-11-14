using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extention.Extentions
{
    internal static class DateTimeExtensions
    {
        public static string ToFriendlyDate(this DateTime date)
        {
            DateTime today = DateTime.Today;
            DateTime yesterday = DateTime.Today.AddDays(-1);

            if (date.Date == today)
                return "today";

            if (date.Date == yesterday)
                return "yesterday";

            string[] months = {
            "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
        };

            return $"{date.Day} {months[date.Month - 1]}, {date.Year}";
        }
    }
}
