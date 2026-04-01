using System;

namespace Exercicio2
{
    internal class Program
    {
        static void Main()
        {
            // Exercise 2:
            // Read the radius value of a circle and print its area with four decimal places.

            double radius = Double.Parse(Console.ReadLine());
            double area = 3.14159 * (Math.Pow(radius, 2));
            Console.WriteLine(Math.Round(area, 4));
        }
    }
}
