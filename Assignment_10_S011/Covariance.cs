using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{
    // Q15: Covariance (out)
    public interface IProducer<out T>
    {
        T GetItem();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog GetItem()
        {
            return new Dog();
        }
    }

    // Q16: Contravariance (in)
    public interface IConsumer<in T>
    {
        void Handle(T item);
    }

    public class AnimalHandler : IConsumer<Animal>
    {
        public void Handle(Animal item)
        {
            Console.WriteLine("Handling an animal.");
        }
    }

}
