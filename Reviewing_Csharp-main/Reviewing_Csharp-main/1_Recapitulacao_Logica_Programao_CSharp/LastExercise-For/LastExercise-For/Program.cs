using System;

namespace LastExercise_For
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int repeatCount;
            do
            {
                Console.Write("Enter a value between 1 and 1000: ");
                repeatCount = Convert.ToInt32(Console.ReadLine());
            } while (!(repeatCount >= 1 && repeatCount <= 1000));

            for (int i = 0; i < repeatCount; i++)
            {
                if (i % 2 == 1)
                    Console.WriteLine(i);
            }
        }
    }
}
