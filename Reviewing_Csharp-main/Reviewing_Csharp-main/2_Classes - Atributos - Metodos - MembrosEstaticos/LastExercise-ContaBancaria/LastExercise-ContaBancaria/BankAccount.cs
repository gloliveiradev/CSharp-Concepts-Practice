using System;
using System.Globalization;

namespace LastExercise_ContaBancaria
{
    public class BankAccount
    {
        private const decimal WithdrawalFee = 5.00m;

        public int AccountNumber { get; private set; }
        public string AccountHolder { get; private set; }
        public decimal Balance { get; private set; }

        public BankAccount(int accountNumber, string accountHolder)
        {
            if (accountNumber <= 0)
            {
                throw new ArgumentException("Account number must be greater than zero.", nameof(accountNumber));
            }

            if (string.IsNullOrWhiteSpace(accountHolder))
            {
                throw new ArgumentException("Account holder is required.", nameof(accountHolder));
            }

            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
        }

        public override string ToString()
        {
            return $"Updated account data:{Environment.NewLine}Account {AccountNumber}, Holder: {AccountHolder}, Balance: $ {Balance.ToString("F2", CultureInfo.InvariantCulture)}";
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than zero.", nameof(amount));
            }

            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdraw amount must be greater than zero.", nameof(amount));
            }

            decimal totalAmount = amount + WithdrawalFee;
            if (totalAmount > Balance)
            {
                throw new InvalidOperationException("Insufficient balance for this withdrawal and fee.");
            }

            Balance -= totalAmount;
        }
    }
}
