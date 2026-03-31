namespace Generics
{
    class Program
    {
        static void Main(string[] args)
        {
            PrintService<int> integerPrintService = new PrintService<int>();

            integerPrintService.AddValue(1);
            integerPrintService.AddValue(2);
            integerPrintService.AddValue(3);

            Console.WriteLine("First value: {0}", integerPrintService.First());
            Console.WriteLine("Values:");
            integerPrintService.Print();


            Console.WriteLine();
            PrintService<string> stringPrintService = new PrintService<string>();
            stringPrintService.AddValue("Americo");
            stringPrintService.AddValue("Henrique");
            stringPrintService.AddValue("Lucio");

            Console.WriteLine("First value: {0}", stringPrintService.First());
            Console.WriteLine("Values:");
            stringPrintService.Print();
        }
    }
}
