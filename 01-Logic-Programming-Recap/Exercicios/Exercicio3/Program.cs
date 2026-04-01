using System;

namespace Exercicio3
{
    internal class Program
    {
        static void Main()
        {
            // Exercise 3: read four integers A, B, C and D. Difference = (A * B - C * D).
            int[] values = new int[4];
            for (int i = 0; i <= 3; i++)
            {
                values[i] = Convert.ToInt32(Console.ReadLine());
            }
            int difference = (values[0] * values[1]) - (values[2] * values[3]);
            Console.WriteLine("DIFFERENCE = " + difference);
        }
    }
}
