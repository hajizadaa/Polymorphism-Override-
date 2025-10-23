using System.Security.AccessControl;

namespace Polymorphism_Override;

public class Card
{
    public long CardNumber { get; }
    public string OwnerName { get; set; }
    public double Balance { get; set; }
    public int AnnualFee { get; set; }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"Deposit Successful\nNew Balance: {Balance}");
    }

    public Card(long cardNumber, string ownerName, double balance, int annualFee)
    {
        CardNumber = cardNumber;
        OwnerName = ownerName;
        Balance = balance;
        AnnualFee = annualFee;
    }

    public virtual void Withdraw(double amount)
    {
        if (Balance - amount >= 0)
        {
            Balance -= amount;
            Console.WriteLine($"Withdraw Successful\nNew Balance: {Balance}");
        }
        else
            Console.WriteLine("Insufficient balance");
    }
}