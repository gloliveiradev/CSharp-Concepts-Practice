using System;

namespace Exercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exercise 5: read two product lines and calculate total payment.
            string[] part1 = Console.ReadLine().Split(" ");
            string[] part2 = Console.ReadLine().Split(" ");
            int part1Quantity = Convert.ToInt32(part1[1]);
            double part1UnitPrice = Convert.ToDouble(part1[2]);
            int part2Quantity = Convert.ToInt32(part2[1]);
            double part2UnitPrice = Convert.ToDouble(part2[2]);
            double total = (part1Quantity * part1UnitPrice) + (part2Quantity * part2UnitPrice);
            Console.WriteLine("Total amount = " + total.ToString("0.00"));
        }
    }
}
