using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{

    // Q12: Multiple constraints
    public class ComparableEntity : IComparable<ComparableEntity>
    {
        public int Value { get; set; }

        public ComparableEntity()
        {
        }

        public int CompareTo(ComparableEntity? other)
        {
            if (other is null)
                return 1;

            return Value.CompareTo(other.Value);
        }
    }

    public class ConstrainedRepository<T>
        where T : class, IComparable<T>, new()
    {
        public T Create()
        {
            return new T();
        }

        public int Compare(T first, T second)
        {
            return first.CompareTo(second);
        }
    }
}
