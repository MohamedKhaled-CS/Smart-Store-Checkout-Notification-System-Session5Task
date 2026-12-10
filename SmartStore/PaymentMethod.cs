namespace SmartStore;

public abstract class PaymentMethod
{
    
    public string AccountHolder
    {
        get; set;
    }

    public void PrintReceipt(double amount)
    {
        Console.WriteLine("*****Recipt*****");
        Console.WriteLine($"{amount}$");
    }

    public abstract void ProcessPayment(double amount);




}

