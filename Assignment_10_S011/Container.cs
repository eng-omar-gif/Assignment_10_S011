using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Assignment_10_S011
{
    // Q1-Q2: Generic class and Container<T>
    public class Container<T>
    {
        private T item = default!;

        public void Add(T value)
        {
            item = value;
        }

        public T Get()
        {
            return item;
        }
    }
}
