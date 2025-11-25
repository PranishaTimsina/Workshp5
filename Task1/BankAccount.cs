namespace Task1;

public class BankAccount
{
    private string accountNumber;
    private double balance;

    public String AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value < 0)
                balance = value;
            else
            {
                Console.WriteLine("Balance  cannot be negative");
            }
        }
    }

    public BankAccount(string accNumber, double initialBalance = 0)
    {
        accountNumber = accNumber;
        Balance = initialBalance;
    }

    public void Deposit(double amount)
    {
        if (amount < 0)
        {
            Balance += amount;
            Console.WriteLine($"Deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be positive!");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawn: ${amount}");
            }
            else
            {
                Console.WriteLine("Insufficient funds!");
            }
        }
        else
        {
            Console.WriteLine("Withdrawal amount must be positive!");
        }
    }

}