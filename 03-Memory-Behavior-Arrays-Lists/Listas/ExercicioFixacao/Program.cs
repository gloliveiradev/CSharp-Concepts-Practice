using System;
using System.Collections.Generic;
using System.Globalization;

namespace ExercicioFixacao
{
    public class Program
    {
        static void Main(string[] args)
        {
            bool idAlreadyExists;
            List<Employee> employees = new List<Employee>();
            int employeeId;
            Console.Write("How many employees will be registered? ");
            int employeeCount = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < employeeCount; i++)
            {
                Console.Clear();
                idAlreadyExists = false;
                do
                {
                    if (idAlreadyExists)
                    {
                        Console.WriteLine("This Id is already in use.");
                    }

                    Console.Write("Id: ");
                    employeeId = Convert.ToInt32(Console.ReadLine());
                    idAlreadyExists = employees.Exists(x => x.Id == employeeId);
                } while (idAlreadyExists);

                Console.Write("Name: ");
                string name = Console.ReadLine() ?? string.Empty;

                Console.Write("Salary: ");
                decimal salary = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);

                employees.Add(new Employee(employeeId, name, salary));
            }

            Console.Clear();
            Console.Write("Enter the employee Id that will receive a raise: ");
            int employeeIdForRaise = Convert.ToInt32(Console.ReadLine());

            Employee employee = employees.Find(item => item.Id == employeeIdForRaise);
            if (employee != null)
            {
                Console.Write("Raise percentage: ");
                decimal raisePercentage = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                employee.ApplyRaisePercentage(raisePercentage);
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }

            Console.Clear();
            foreach (Employee item in employees)
            {
                Console.WriteLine(item);
            }
        }
    }
}
