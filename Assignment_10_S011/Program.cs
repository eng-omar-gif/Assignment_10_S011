namespace Assignment_10_S011
{

    public class Program
    {
        public static void Main()
        {
            // Q1-Q2: Container<T>
            Container<int> container = new Container<int>();
            container.Add(25);
            Console.WriteLine("Container: " + container.Get());

            // Q3: Pair<TKey, TValue>
            Pair<int, string> student = new Pair<int, string>(1, "Omar");
            Console.WriteLine($"Pair: {student.Key}, {student.Value}");

            // Q4: Swap<T>
            int firstNumber = 10;
            int secondNumber = 20;
            GenericMethods.Swap(ref firstNumber, ref secondNumber);
            Console.WriteLine($"Swap: {firstNumber}, {secondNumber}");

            // Q5: FindMax<T>
            Console.WriteLine("Maximum: " + GenericMethods.FindMax(10, 25));

            // Q6: IRepository<T>
            ProductRepository productRepository = new ProductRepository();
            productRepository.Add("Laptop");
            Console.WriteLine("Repository: " + productRepository.GetById(1));

            // Q7: struct constraint
            ValueHolder<int> valueHolder = new ValueHolder<int>();
            valueHolder.Value = 100;
            Console.WriteLine("Value holder: " + valueHolder.Value);

            // Q8: class constraint
            ReferenceHolder<string> referenceHolder = new ReferenceHolder<string>();
            referenceHolder.Value = "Hello";
            Console.WriteLine("Reference holder: " + referenceHolder.Value);

            // Q9: new() constraint
            Factory<Employee> employeeFactory = new Factory<Employee>();
            Employee employee = employeeFactory.Create();
            Console.WriteLine("Factory: " + employee.Name);

            // Q10: Interface constraint
            Printer<Report> printer = new Printer<Report>();
            printer.PrintItem(new Report());

            // Q11: Base class constraint
            AnimalCare<Dog> animalCare = new AnimalCare<Dog>();
            animalCare.Feed(new Dog());

            // Q12: Multiple constraints
            ConstrainedRepository<ComparableEntity> constrainedRepository =
                new ConstrainedRepository<ComparableEntity>();

            ComparableEntity entity1 = new ComparableEntity { Value = 5 };
            ComparableEntity entity2 = new ComparableEntity { Value = 10 };
            Console.WriteLine(
                "Comparison: " + constrainedRepository.Compare(entity1, entity2));

            // Q13: default keyword
            Console.WriteLine("Default int: " + GenericMethods.GetDefault<int>());
            Console.WriteLine("Default string: " +
                              (GenericMethods.GetDefault<string>() ?? "null"));

            // Q14: SafeList<T>
            SafeList<int> safeList = new SafeList<int>();
            safeList.Add(10);
            safeList.Add(20);
            Console.WriteLine("SafeList valid index: " + safeList.Get(0));
            Console.WriteLine("SafeList invalid index: " + safeList.Get(5));

            // Q15: Covariance
            IProducer<Dog> dogProducer = new DogProducer();
            IProducer<Animal> animalProducer = dogProducer;
            Animal producedAnimal = animalProducer.GetItem();
            Console.WriteLine("Covariance: " + producedAnimal.GetType().Name);

            // Q16: Contravariance
            IConsumer<Animal> animalConsumer = new AnimalHandler();
            IConsumer<Dog> dogConsumer = animalConsumer;
            dogConsumer.Handle(new Dog());

            // Q18: Static members in generic types
            Counter<int> first = new Counter<int>();
            Counter<int> second = new Counter<int>();

            Counter<string> third = new Counter<string>();
            Console.WriteLine("Counter<int>: " + Counter<int>.Count);
            Console.WriteLine("Counter<string>: " + Counter<string>.Count);

            // Q19: Generic inheritance
            StringRepository stringRepository = new StringRepository();
            stringRepository.Save("Book");

            SpecialRepository<int> specialRepository =
                new SpecialRepository<int>();
            specialRepository.Save(500);

            // Q20: Cache<TKey, TValue>
            Cache<string, string> cache = new Cache<string, string>();
            cache.Add("username", "Omar", TimeSpan.FromSeconds(5));

            Console.WriteLine("Cache contains username: " + cache.Contains("username"));
            Console.WriteLine("Cache value: " + cache.Get("username"));

            cache.Remove("username");
            Console.WriteLine("After removal: " + cache.Contains("username"));
        }
    }

}