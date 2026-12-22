using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{

    // Q4: Generic method
    public static class GenericMethods
    {
        public static void Swap<T>(ref T first, ref T second)
        {
            T temporary = first;
            first = second;
            second = temporary;
        }

        // Q5: Generic method with an interface constraint
        public static T FindMax<T>(T first, T second) where T : IComparable<T>
        {
            return first.CompareTo(second) >= 0 ? first : second;
        }

        // Q13: The default keyword in generics
        public static T GetDefault<T>()
        {
            return default!;
        }
    }

}
