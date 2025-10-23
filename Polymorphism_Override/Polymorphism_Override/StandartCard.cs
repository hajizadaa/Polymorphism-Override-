namespace Polymorphism_Override;

public class StandartCard(long cardNumber, string ownerName, double balance, int annualFee) : Card(cardNumber, ownerName, balance, annualFee)
{
    public override void Withdraw(double amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            Balance += (amount / 100);
            Console.WriteLine($"Withdraw Successful\nNew Balance: {Balance}");
        }
        else
            Console.WriteLine("Insufficient balance");
    }
}