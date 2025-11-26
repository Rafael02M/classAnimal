using System;

namespace Project
{
    public class Animal
    {
        public string Name { get; set; }

        public virtual void Speak()
        {
            Console.WriteLine("Animal sound");
        }
    }

    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine($"{Name}");
        }
    }

    public class Cat : Animal
    {
        public override void Speak()
        {
            Console.WriteLine($"{Name}");
        }
    }

    public class Cow : Animal
    {
        public override void Speak()
        {
            Console.WriteLine($"{Name}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Animal[] animals = new Animal[3];

            animals[0] = new Dog { Name = "Woof!" };
            animals[1] = new Cat { Name = "Meow!" };
            animals[2] = new Cow { Name = "Moo!" };

            for (int i = 0; i < animals.Length; i++)
            {
                animals[i].Speak();
            }
        }
    }
}