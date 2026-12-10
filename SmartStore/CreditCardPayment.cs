namespace SmartStore;

public class CreditCardPayment : PaymentMethod
{
     public override void ProcessPayment(double amount)
    {
        Console.WriteLine($"Price: {amount}$");
        Console.WriteLine("Please Enter Your CreditCard: ");
    }
}