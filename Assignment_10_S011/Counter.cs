using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{
    // Q18: Static members in generic types
    public class Counter<T>
    {
        public static int Count = 0;

        public Counter()
        {
            Count++;
        }
    }

    // Q19: Inheriting from a generic class
    public class GenericRepository<T>
    {
        public void Save(T item)
        {
            Console.WriteLine("Item saved: " + item);
        }
    }
    // Derived class chooses a concrete type.
    public class StringRepository : GenericRepository<string>
    {
    }

    // Derived class remains generic.
    public class SpecialRepository<T> : GenericRepository<T>
    {
    }
}
