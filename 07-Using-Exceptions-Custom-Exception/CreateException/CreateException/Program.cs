using System;
using System.Globalization;

namespace CreateException
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Account account = new Account(8021, "Gustavo", 500.00m, 600.00m);

                Console.Write("Enter amount to withdraw: ");
                decimal amount = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                account.Withdraw(amount);

                Console.WriteLine($"New balance: {account.Balance.ToString("F2", CultureInfo.InvariantCulture)}");
            }
            catch (DomainException e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}
