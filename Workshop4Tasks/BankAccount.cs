using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop4Tasks
{
    public class BankAccount
    {
        private double balance; // private field
        public void Deposit(double amount) { balance += amount; }
        public void Withdraw(double amount)
        {
            if (amount <= balance) balance -= amount;
        }
        public double GetBalance() { return balance; }
    }
}
