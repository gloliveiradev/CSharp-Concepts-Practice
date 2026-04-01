using System;
using System.Globalization;

namespace Exercicio3_FuncionarioImposto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Gross salary: ");
            decimal grossSalary = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

            Console.Write("Tax: ");
            decimal tax = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

            EmployeeTaxProfile employee = new EmployeeTaxProfile(name, grossSalary, tax);

            Console.WriteLine("Employee: " + employee);
            Console.Write("Enter the percentage to increase salary: ");
            decimal percentage = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
            employee.IncreaseSalary(percentage);
            Console.WriteLine("Updated data: " + employee);
        }
    }
}
