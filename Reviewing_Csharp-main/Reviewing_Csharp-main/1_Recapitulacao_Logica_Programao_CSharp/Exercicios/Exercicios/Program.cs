using System;

namespace Exercicios
{
    internal class Program
    {
        static void Main()
        {
            // Exercise 1: Read 2 values and print the sum.
            for (int i = 0; i < 3; i++)
            {
                int num1 = Convert.ToInt32(Console.ReadLine());
                int num2 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Sum = " + (num1 + num2));
            }
        }
    }
}
