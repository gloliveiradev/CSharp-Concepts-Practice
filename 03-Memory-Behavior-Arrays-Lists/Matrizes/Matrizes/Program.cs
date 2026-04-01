using System;

namespace Matrizes
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            Console.Write("Enter the matrix order (N for an NxN matrix): ");
            int order = Convert.ToInt32(Console.ReadLine());
            int negativeValuesCount = 0;

            int[,] matrix = new int[order, order];
            for (int i = 0; i < order; i++)
            {
                string[] values = Console.ReadLine().Split(' ');
                for (int j = 0; j < order; j++)
                {
                    int currentValue = int.Parse(values[j]);
                    if (currentValue < 0)
                    {
                        negativeValuesCount++;
                    }

                    matrix[i, j] = currentValue;
                }
            }

            Console.Write("Main diagonal: ");
            for (int i = 0; i < order; i++)
            {
                for (int j = 0; j < order; j++)
                {
                    if (i == j)
                    {
                        Console.Write(matrix[i, j] + " ");
                    }
                }
            }

            Console.WriteLine("\nNegative values count: " + negativeValuesCount);
        }
    }
}
