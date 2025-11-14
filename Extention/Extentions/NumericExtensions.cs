using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extention.Extentions
{
    internal static class NumericExtensions
    {
        public static bool IsInRange<T>(this T number, T min, T max) where T : IComparable<T>
        {
            return number.CompareTo(min) >= 0 && number.CompareTo(max) <= 0;
        }
    }
}
