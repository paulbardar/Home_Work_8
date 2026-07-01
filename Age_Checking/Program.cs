using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Age_Checking
    
// Створить власний клас виключення InvalidAgeException, що успадковує від
// ArgumentException . Реалізуйте клас Person, у якому є властивість Age. 
// Якщо значення age менше 0 або більше 120, викидайте виняток InvalidAgeException.
// Перевірте роботу класу, створивши кілька об’єктів Person з різними значеннями віку
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Check your Age, World!");

            List<Person> createdPeople = new List<Person>();
            int successCount = 0;

            var persons = new[]
        {
            new { Name = "Oleksander", Age = 25 },
            new { Name = "", Age = 30 },            
            new { Name = "Marie", Age = -5 },
            new { Name = "Donald", Age = 80 }
        };

            Console.WriteLine("=== DATA PROCESSING STAGE ===\n");
            foreach (var data in persons)
            {
                try
                {
                    Console.WriteLine($"Attempt to create Person: '{data.Name}', {data.Age} years.");
                    Person person = new Person(data.Name, data.Age);

                    createdPeople.Add(person);
                    successCount++;

                    Console.WriteLine($"Успіх! Створено: {person.Name}, вік: {person.Age}\n");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"[Error] {ex.Message}");
                    if (!string.IsNullOrEmpty(ex.ParamName))
                    {
                        Console.WriteLine($"[Parametr] {ex.ParamName}");
                    }
                    Console.WriteLine();
                }
            }

            Console.WriteLine("=== FINAL REPORT ===");
            Console.WriteLine($"Total objects successfully created: {successCount}\n");

            if(createdPeople.Count > 0) 
            {
                Console.WriteLine("=== Total objects successfully created ===");
                foreach (var person in createdPeople)
                {
                    Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
                }
            }
            else
            {
                Console.WriteLine("No object was created..");
            }
        }
    }

    public class InvalidAgeException : ArgumentException
    {
        public InvalidAgeException() : base("Uncorrect Age.") { }

        public InvalidAgeException(string message, string paramName) : base(message, paramName) { }

    }

    public class Person
    {
        private string _name;
        private int _age;

        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if(string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be empty or whitespace.", nameof(Name));
                }
                _name = value;
            }
        }
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                if (value < 0 || value > 120)
                {
                    throw new InvalidAgeException("Age must be between 0 and 120.", nameof(Age));
                }
                _age = value;
            }
        }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}

