namespace Polymorphism_Override;

public class BusinessCard(long cardNumber, string ownerName, double balance, int annualFee) : Card(cardNumber, ownerName, balance, annualFee)
{
    public override void Withdraw(double amount)
    {

        if (Balance >= (amount + 2))
        {
            Balance -= (amount + 2);
            Console.WriteLine($"Withdraw Successful\nNew Balance: {Balance}");
        }
        else
            Console.WriteLine("Insufficient balance");
    }
}