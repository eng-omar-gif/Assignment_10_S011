using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{

    // Q7: struct constraint
    public class ValueHolder<T> where T : struct
    {
        public T Value { get; set; }
    }
}
