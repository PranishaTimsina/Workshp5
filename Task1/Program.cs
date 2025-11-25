namespace Task1;

class Program
{
    static void Main()
    {
        BankAccount myAccount = new BankAccount("ACC123456", 1000);

        Console.WriteLine($"Account Number: {myAccount.AccountNumber}");
        Console.WriteLine($"Initial Balance: ${myAccount.Balance}");

        myAccount.Deposit(500);
        myAccount.Withdraw(200);
        myAccount.Withdraw(2000);

        Console.WriteLine($"Final Balance: ${myAccount.Balance}");
    }
}