using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{

    // Q9: new() constraint
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }
}
