using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extention.Extentions
{
    internal static class StringExtensions
    {
        public static int WordCount(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
