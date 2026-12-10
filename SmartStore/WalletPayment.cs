namespace SmartStore;

public class WalletPayments : PaymentMethod
{
    public override void ProcessPayment(double amount)
    {
        Console.WriteLine($"Price: {amount}");
        Console.WriteLine("Please Enter Your Wallet No.: ");
        Console.WriteLine("Operation Done Successfully!");
    }
}