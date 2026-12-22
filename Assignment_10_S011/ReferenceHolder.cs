using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{
    // Q8: class constraint
    public class ReferenceHolder<T> where T : class
    {
        public T? Value { get; set; }
    }
}
