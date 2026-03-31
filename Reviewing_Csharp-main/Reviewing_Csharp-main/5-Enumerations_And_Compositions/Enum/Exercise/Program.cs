using Exercise.Class;
using Exercise.ENUMS;
using System;
using System.Globalization;

namespace Exercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter department name: ");
            string department = Console.ReadLine() ?? string.Empty;
            Console.WriteLine("Enter worker data:");
            Console.Write("Name: ");
            string name = Console.ReadLine();
            Console.Write("Level (Junior/Pleno/Senior): ");
            string level = Console.ReadLine();
            WorkerLevel workerLevel = (WorkerLevel)Enum.Parse(typeof(WorkerLevel), level);
            Console.Write("Base salary: ");
            decimal baseSalary = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
            Worker worker = new Worker(name: name, level: workerLevel, baseSalary: baseSalary, department: department);
            
            Console.Write("How many contracts for this worker? ");
            int amountContract = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < amountContract; i++)
            {
                Console.WriteLine($"Enter #{i + 1} contract data:");
                Console.Write("Date (DD/MM/YYYY): ");
                DateTime date = DateTime.ParseExact(Console.ReadLine() ?? string.Empty, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                Console.Write("Value per hour: ");
                decimal valuePerHour = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                Console.Write("Duration (hours): ");
                int hours = Convert.ToInt32(Console.ReadLine());
                
                HourContract hourContract = new HourContract(date: date, valuePerHour: valuePerHour, hours: hours);
                
                worker.AddContract(hourContract);
            }

            Console.Write("Enter month and year to calculate income (MM/YYYY): ");
            DateTime incomeReference = DateTime.ParseExact(Console.ReadLine() ?? string.Empty, "MM/yyyy", CultureInfo.InvariantCulture);
            Console.WriteLine($"Name: {worker.Name}");
            Console.WriteLine($"Department: {worker.Department.Name}");
            Console.WriteLine($"Income for {incomeReference:MM/yyyy}: {worker.Income(incomeReference.Year, incomeReference.Month).ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}
