namespace Polymorphism_Override;

class Program
{
    static void Main(string[] args)
    {
        StandartCard scard = new StandartCard(1234_5678_9012_3456,"Emily Bronte", 120, 100);
        PremiumCard pcard = new PremiumCard(2335_5748_9862_3758, "Maksim Gorki", 0, 10);
        BusinessCard bcard = new BusinessCard(2245_5676_9617_8459, "Cormac McCarthy", 100, 1000);
        
        scard.Withdraw(20);
        pcard.Withdraw(10);
        bcard.Withdraw(50);
        pcard.Deposit(1000);
        pcard.Withdraw(500);
    }
    
}