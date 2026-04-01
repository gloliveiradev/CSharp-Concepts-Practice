using System;
using System.Collections.Generic;

namespace Listas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();
            // Add elements to the list.
            names.Add("Hise");
            names.Add("Jorge");
            names.Add("Henrique");
            names.Add("Gustavo");
            names.Add("Julio");

            // Insert at a specific index.
            names.Insert(2, "Americo");
            
            // List size.
            Console.WriteLine(names.Count);

            // Find first and last matching items.
            string firstMatch = names.Find(item => item.Contains("ise"));
            string lastMatch = names.FindLast(item => item.Contains("vo"));

            // Build a second list with a lambda expression.
            List<string> fiveLetterNames = names.FindAll(item => item.Length == 5);

            // Remove one specific value.
            names.Remove("Hise");

            // Remove all matching values.
            names.RemoveAll(item => item.Length == 5);

            // Remove by index.
            names.RemoveAt(0);

            // Remove by index range.
            // names.RemoveRange(0, 5);
            // foreach (var item in names)
            //{
            //    Console.WriteLine(item);
            //}

            _ = firstMatch;
            _ = lastMatch;
            _ = fiveLetterNames;
        }
    }
}
