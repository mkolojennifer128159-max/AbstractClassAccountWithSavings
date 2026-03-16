using System;

abstract class Account
{
    public int accountNo;
    public double balance;

    public void Deposit(double amount)
    {
        balance += amount;
    }

    public abstract void Withdraw(double amount);

    public void CheckBalance()
    {
        Console.WriteLine("Balance: " + balance);
    }
}

class Savings : Account
{
    public double interestRate = 5;

    public override void Withdraw(double amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawn: " + amount);
        }
        else
        {
            Console.WriteLine("Insufficient Balance");
        }
    }
}

class Current : Account
{
    public double overdraftLimit = 1000;

    public override void Withdraw(double amount)
    {
        if (amount <= balance + overdraftLimit)
        {
            balance -= amount;
            Console.WriteLine("Withdrawn: " + amount);
        }
        else
        {
            Console.WriteLine("Overdraft limit exceeded");
        }
    }
}

class Program
{
    static void Main()
    {
        Savings s = new Savings();
        s.accountNo = 101;
        s.Deposit(5000);
        s.Withdraw(2000);
        s.CheckBalance();

        Current c = new Current();
        c.accountNo = 201;
        c.Deposit(3000);
        c.Withdraw(3500);
        c.CheckBalance();
    }
}