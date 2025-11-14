using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extention
{
    internal static class ListExtensions
    {
        public static void ReverseList<T>(this List<T> list)
        {
            int left = 0;
            int right = list.Count - 1;

            while (left < right)
            {
                (list[left], list[right]) = (list[right], list[left]);
                left++;
                right--;
            }
        }
    }
}
