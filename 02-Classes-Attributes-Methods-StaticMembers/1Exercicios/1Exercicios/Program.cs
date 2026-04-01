using System;

namespace _1Exercicios
{
    internal class Program
    {
        static void Main()
        {
            Person person1 = new Person();
            Person person2 = new Person();
            Console.WriteLine("First person data:");
            Console.Write("Name: ");
            person1.Name = Console.ReadLine();
            Console.Write("Age: ");
            person1.Age = int.Parse(Console.ReadLine());

            Console.WriteLine("Second person data:");
            Console.Write("Name: ");
            person2.Name = Console.ReadLine();
            Console.Write("Age: ");
            person2.Age = int.Parse(Console.ReadLine());

            if (person1.Age > person2.Age)
            {
                Console.WriteLine("Older person: " + person1.Name);
            }
            else if (person1.Age < person2.Age)
            {
                Console.WriteLine("Older person: " + person2.Name);
            }
            else
            {
                Console.WriteLine("Same age!");
            }
        }
    }
}
