using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{

    // Q11: Base class constraint
    public class Animal
    {
        public void Eat()
        {
            Console.WriteLine("Animal is eating.");
        }
    }

    public class Dog : Animal
    {
    }

    public class AnimalCare<T> where T : Animal
    {
        public void Feed(T animal)
        {
            animal.Eat();
        }
    }
}
