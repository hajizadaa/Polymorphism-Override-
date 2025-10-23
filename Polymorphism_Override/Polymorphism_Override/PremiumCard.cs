namespace Polymorphism_Override;

public class PremiumCard(long cardNumber, string ownerName, double balance, int annualFee) : Card(cardNumber, ownerName, balance, annualFee)
{
    public double MonthlyWithdraw { get; set; }
    public override void Withdraw(double amount)
    {
        MonthlyWithdraw += amount;
        if (MonthlyWithdraw < 5000)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Balance += (amount * 3 / 100);
                Console.WriteLine($"Withdraw Successful\nNew Balance: {Balance}");
            }
            else
                Console.WriteLine("Insufficient balance");
        }
        else
            Console.WriteLine("Monthly Limit Proceed");
    }
}