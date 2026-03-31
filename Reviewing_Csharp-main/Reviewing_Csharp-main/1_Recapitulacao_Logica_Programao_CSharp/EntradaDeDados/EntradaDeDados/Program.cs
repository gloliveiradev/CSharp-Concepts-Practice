using System;
using System.Globalization;

namespace EntradaDeDados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int num1 = Convert.ToInt32(Console.ReadLine());
            //char sexo = Convert.ToChar(Console.ReadLine());
            //double num2 = Double.Parse(Console.ReadLine());
            //string  []vetor = Console.ReadLine().Split(' ');
            //string x = vetor[0];
            //char x1 = Convert.ToChar(vetor[1]);
            //int x2 = Convert.ToInt32(vetor[2]);
            //double x3 = Double.Parse(vetor[3]);
            //Console.WriteLine(num1+"\n"+sexo+"\n"+num2+"\n"+x+"\n"+x1+"\n"+x2+"\n"+x3);


            // Fixation exercise
            Console.WriteLine("Enter your name:");
            string name = Console.ReadLine();
            Console.WriteLine("How many rooms are there in your house?");
            int roomCount = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the price of a product:");
            double price = Double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            string[] attributes = Console.ReadLine().Split(" ");
            string attr1 = attributes[0];
            int attr2 = Convert.ToInt32(attributes[1]);
            double attr3 = Double.Parse(attributes[2]);
            Console.Clear();
            Console.WriteLine(name + "\n" + roomCount + "\n" + price + "\n" + attr1 + "\n" + attr2 + "\n" + attr3);

        }
    }
}
