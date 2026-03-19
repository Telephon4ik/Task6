using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6
{
    class BankAccount
    {
        public string accountNumber;
        public double balance;
        public BankAccount(string accountNumber)
        {
            this.accountNumber = accountNumber;
            this.balance = 0;
        }

        public string Deposit(double amount)
        {
            balance += amount;
            return $"Внесено {amount}. Текущий баланс: {balance}";
        }

        public string Withdraw(double amount)
        {
            if (amount > balance)
            {
                return $"Недостаточно средств для снятия {amount}. Текущий баланс: {balance}";
            }

            balance -= amount;
            return $"Снято {amount}. Текущий баланс: {balance}";
        }
    }
}
