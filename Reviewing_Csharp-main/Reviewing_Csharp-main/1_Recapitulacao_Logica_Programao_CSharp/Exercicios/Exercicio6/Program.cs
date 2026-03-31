using System;

namespace Exercicio6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Exercise 6
            string[] vet = Console.ReadLine().Split(" ");
            double A = Convert.ToDouble(vet[0]);
            double B = Convert.ToDouble(vet[1]);
            double C = Convert.ToDouble(vet[2]);
            Console.WriteLine("TRIANGLE = " + ((A * C) / 2).ToString("0.000"));
            Console.WriteLine("CIRCLE = " + (Math.Pow(C, 2) * 3.14159).ToString("0.000"));
            Console.WriteLine("TRAPEZOID = " + (((A + B) * C) / 2).ToString("0.000"));
            Console.WriteLine("SQUARE = " + (Math.Pow(B, 2)).ToString("0.000"));
            Console.WriteLine("RECTANGLE = " + (A * B).ToString("0.000"));
        }
    }
}
