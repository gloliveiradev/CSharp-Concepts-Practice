namespace CreateException
{
    public class Account
    {
        public int Number { get; }
        public string Holder { get; }
        public decimal Balance { get; private set; }
        public decimal WithdrawLimit { get; }

        public Account(int number, string holder, decimal initialBalance, decimal withdrawLimit)
        {
            if (number <= 0)
            {
                throw new DomainException("Account number must be greater than zero.");
            }

            if (string.IsNullOrWhiteSpace(holder))
            {
                throw new DomainException("Account holder name is required.");
            }

            if (initialBalance < 0)
            {
                throw new DomainException("Initial balance cannot be negative.");
            }

            if (withdrawLimit <= 0)
            {
                throw new DomainException("Withdraw limit must be greater than zero.");
            }

            Number = number;
            Holder = holder;
            Balance = initialBalance;
            WithdrawLimit = withdrawLimit;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new DomainException("Deposit amount must be greater than zero.");
            }

            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new DomainException("Withdraw amount must be greater than zero.");
            }

            if (amount > WithdrawLimit)
            {
                throw new DomainException("Withdraw error: The amount exceeds the withdraw limit.");
            }

            if (amount > Balance)
            {
                throw new DomainException("Withdraw error: Not enough balance.");
            }

            Balance -= amount;
        }
    }
}
