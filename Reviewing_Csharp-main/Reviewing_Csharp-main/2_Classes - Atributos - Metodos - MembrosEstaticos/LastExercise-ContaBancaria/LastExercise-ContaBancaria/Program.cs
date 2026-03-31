using System;
using System.Globalization;

namespace LastExercise_ContaBancaria
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter account number: ");
            int accountNumber = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter account holder: ");
            string accountHolder = Console.ReadLine() ?? string.Empty;
            BankAccount bankAccount = new BankAccount(accountNumber, accountHolder);

            Console.Write("Will there be an initial deposit (y/n)? ");
            string initialDepositOption = Console.ReadLine() ?? string.Empty;
            if (initialDepositOption.Equals("y", StringComparison.OrdinalIgnoreCase))
            {
                Console.Write("Enter the initial deposit amount: ");
                decimal initialDeposit = decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture);
                bankAccount.Deposit(initialDeposit);
            }

            Console.WriteLine($"Account data:{Environment.NewLine}Account {bankAccount.AccountNumber}, Holder: {bankAccount.AccountHolder}, Balance: $ {bankAccount.Balance.ToString("F2", CultureInfo.InvariantCulture)}");

            Console.Write("Enter a deposit amount: ");
            bankAccount.Deposit(decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture));
            Console.WriteLine(bankAccount);
            
            Console.Write("Enter a withdrawal amount: ");
            bankAccount.Withdraw(decimal.Parse(Console.ReadLine() ?? "0", CultureInfo.InvariantCulture));
            Console.WriteLine(bankAccount);
        }
    }
}
