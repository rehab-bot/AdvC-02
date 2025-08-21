using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdvC_02
{
    internal class List
    { public static  int countGreater<T>(List<T> arr, T value) where T : IComparable<T>
        {
            int count = 0;
            foreach (T item in arr)
            {
                if (item.CompareTo(value) > 0)
                {
                    count++;
                }
            }
            return count;
        }
    }
}
