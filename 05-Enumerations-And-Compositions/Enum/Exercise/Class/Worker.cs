using Exercise.ENUMS;
using System.Collections.Generic;

namespace Exercise.Class
{
    public class Worker
    {
        public string Name { get; set; }
        public WorkerLevel Level { get; set; }
        public decimal BaseSalary { get; set; }
        public Department Department { get; set; }
        public List<HourContract> Contracts { get; } = new List<HourContract>();
        
        public Worker(string name, WorkerLevel level, decimal baseSalary, string department)
        {
            Name = name;
            Level = level;
            BaseSalary = baseSalary;
            Department = new Department(department);
        }

        public void AddContract(HourContract contract)
        {
            Contracts.Add(contract);
        }
        
        public void RemoveContract(HourContract contract)
        {
            Contracts.Remove(contract);
        }
        
        public decimal Income(int year, int month)
        {
            decimal salary = BaseSalary;

            foreach (HourContract item in Contracts)
            {
                if (item.Date.Year == year && item.Date.Month == month)
                {
                    salary += item.TotalValue();
                }
            }

            return salary;
        }
    }
}
