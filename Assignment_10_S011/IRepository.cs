using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{
    // Q6: Generic interface
    public interface IRepository<T>
    {
        void Add(T item);
        T GetById(int id);
        void Delete(int id);
    }
}
