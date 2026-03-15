using System;

public abstract class BankAccount
{
    public string AccountNumber { get; set; }
    public string Name { get; set; }

    protected decimal balance;

    public abstract void Deposit(decimal amount);
    public abstract void Withdraw(decimal amount);

    public void ShowBalance()
    {
        Console.WriteLine("Account Number: " + AccountNumber);
        Console.WriteLine("Current Balance: " + balance);
    }
}

public class SavingsAccount : BankAccount
{
    public override void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount must be positive.");
            return;
        }

        balance += amount;
        Console.WriteLine("Deposit Successful");
    }

    public override void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Amount must be positive.");
            return;
        }

        if (balance >= amount)
        {
            balance -= amount;
            Console.WriteLine("Withdraw Successful");
        }
        else
        {
            Console.WriteLine("Insufficient Balance");
        }
    }
}

class Program
{
    static void Main()
    {
        BankAccount acc = new SavingsAccount();

        Console.Write("Enter Account Number: ");
        acc.AccountNumber = Console.ReadLine();

        Console.Write("Enter Name: ");
        acc.Name = Console.ReadLine();

        while (true)
        {
            Console.WriteLine("\n1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Show Balance");
            Console.WriteLine("4. Exit");

            Console.Write("Enter choice: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int choice))
            {
                Console.WriteLine("Please enter a number (1-4).");
                continue;
            }

            switch (choice)
            {
                case 1:
                    Console.Write("Enter amount: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal d))
                        acc.Deposit(d);
                    else
                        Console.WriteLine("Invalid amount.");
                    break;

                case 2:
                    Console.Write("Enter amount: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal w))
                        acc.Withdraw(w);
                    else
                        Console.WriteLine("Invalid amount.");
                    break;

                case 3:
                    acc.ShowBalance();
                    break;

                case 4:
                    return;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }
}