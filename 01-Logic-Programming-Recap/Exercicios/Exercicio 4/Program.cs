using System;

namespace Exercicio_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exercise 4:
            // Read employee number, worked hours and hourly rate.
            // Then print employee number and salary with two decimal places.
            for (int i = 0; i < 3; i++)
            {
                int number = Convert.ToInt32(Console.ReadLine());
                int hours = Convert.ToInt32(Console.ReadLine());
                double valuePerHour = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("NUMBER = " + number);
                Console.WriteLine("SALARY = " + " U$ " + (hours * valuePerHour).ToString("0.00"));
            }
        }
    }
}
