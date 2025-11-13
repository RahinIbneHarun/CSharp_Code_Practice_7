using System;

namespace BankApp
{
    public class BankAccount
    {
        public string AccountNumber { get; private set; }
        public string AccountName { get; private set; }
        public double Balance { get; private set; }

        public BankAccount(string accountNumber, string accountName, double initialBalance)
        {
            AccountNumber = accountNumber;
            AccountName = accountName;
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive!");

            Balance += amount;
            Console.WriteLine($"{AccountName} deposited {amount}. New balance: {Balance}");
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdraw amount must be positive!");

            if (amount > Balance)
                throw new ArgumentException("Not enough balance to withdraw!");

            Balance -= amount;
            Console.WriteLine($"{AccountName} withdrew {amount}. Remaining balance: {Balance}");
        }

        public void Transfer(BankAccount toAccount, double amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Transfer amount must be positive!");

            if (amount > Balance)
                throw new ArgumentException("Not enough balance to transfer!");

            this.Balance -= amount;
            toAccount.Balance += amount;

            Console.WriteLine($"{AccountName} transferred {amount} to {toAccount.AccountName}. New balance: {Balance}");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Account: {AccountName} | Number: {AccountNumber} | Balance: {Balance}");
        }
    }
}
