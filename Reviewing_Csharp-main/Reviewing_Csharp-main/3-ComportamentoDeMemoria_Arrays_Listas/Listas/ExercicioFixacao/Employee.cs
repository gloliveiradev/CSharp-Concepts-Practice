using System.Globalization;

namespace ExercicioFixacao
{
    public class Employee
    {
        public int Id { get; }
        public string Name { get; }
        public decimal Salary { get; private set; }

        public Employee(int id, string name, decimal salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }

        public void ApplyRaisePercentage(decimal percentage)
        {
            if (percentage <= 0)
            {
                return;
            }

            Salary += Salary * (percentage / 100m);
        }

        public override string ToString()
        {
            return $"{Id}: Name: {Name}, Salary: ${Salary.ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
