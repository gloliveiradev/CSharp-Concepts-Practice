using System;

namespace Matrix_Fixacao
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many rows does the matrix have? ");
            int rows = Convert.ToInt32(Console.ReadLine());
            Console.Write("How many columns does the matrix have? ");
            int columns = Convert.ToInt32(Console.ReadLine());

            string[] values = new string[columns];
            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                values = Console.ReadLine().Split(' ');
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = Convert.ToInt32(values[j]);
                }
            }

            Console.Write("What value do you want to find? ");
            int value = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (matrix[i, j] == value)
                    {
                        Console.WriteLine("Position: " + i + ", " + j);
                        if (j > 0)
                        {
                            Console.WriteLine("Left: " + matrix[i, j - 1]);
                        }

                        if (i > 0)
                        {
                            Console.WriteLine("Up: " + matrix[i - 1, j]);
                        }

                        if (j < columns - 1)
                        {
                            Console.WriteLine("Right: " + matrix[i, j + 1]);
                        }

                        if (i < rows - 1)
                        {
                            Console.WriteLine("Down: " + matrix[i + 1, j]);
                        }
                    }
                }

                Console.WriteLine();
            }
        }
    }
}
