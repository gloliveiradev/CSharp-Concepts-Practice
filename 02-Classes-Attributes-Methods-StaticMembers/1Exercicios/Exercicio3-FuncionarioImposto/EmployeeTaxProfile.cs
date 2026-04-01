using System.Globalization;

namespace Exercicio3_FuncionarioImposto
{
    public class EmployeeTaxProfile
    {
        public string Name { get; private set; }
        public decimal GrossSalary { get; private set; }
        public decimal Tax { get; private set; }

        public EmployeeTaxProfile(string name, decimal grossSalary, decimal tax)
        {
            Name = name;
            GrossSalary = grossSalary;
            Tax = tax;
        }

        public decimal NetSalary()
        {
            return GrossSalary - Tax;
        }

        public void IncreaseSalary(decimal percentage)
        {
            if (percentage <= 0)
            {
                return;
            }

            GrossSalary += GrossSalary * (percentage / 100m);
        }

        public override string ToString()
        {
            return $"{Name}, $ {NetSalary().ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
