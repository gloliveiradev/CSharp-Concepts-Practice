using System;

namespace Exercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int startHour = int.Parse(Console.ReadLine());
            int endHour = int.Parse(Console.ReadLine());
            if (endHour <= startHour)
                Console.WriteLine("THE GAME LASTED " + (24 - startHour + endHour));
            else
                Console.WriteLine("The game lasted " + (endHour - startHour));

     
        }
    }
}
