using System;

namespace UtilizandoSplit
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] splitValues = Console.ReadLine().Split(' ');
            string fruit1 = splitValues[0];
            string fruit2 = splitValues[1];
            string fruit3 = splitValues[2];
            Console.WriteLine(fruit1 + "\n" + fruit2 + '\n' + fruit3);
        }
    }
}
