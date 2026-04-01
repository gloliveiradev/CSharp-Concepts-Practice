using System;

namespace Nulaable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double? value = null;
            double? value2 = 5.0;

            // Returns the value or the default value for the type.
            Console.WriteLine(value.GetValueOrDefault());
            Console.WriteLine(value2.GetValueOrDefault());

            // Indicates whether the nullable instance has a value.
            Console.WriteLine(value.HasValue);
            Console.WriteLine(value2.HasValue);


            if (value.HasValue)
                Console.WriteLine(value.Value);
            
            if (value2.HasValue)
                Console.WriteLine(value2.Value);

            double? x = null;
            double y = 10;

            double a = x ?? y;
            Console.WriteLine(a);
        }
    }
}
