namespace SmartStore;


public class OrderCheckout  
{
private PaymentMethod payment;
private INotifier notifier;

 
public OrderCheckout (PaymentMethod payment, INotifier notifier)
   {
      this.payment = payment;
      this.notifier = notifier;
   }

public void Checkout (double amount)
   {
      payment.ProcessPayment(amount);
      payment.PrintReceipt(amount);
      notifier.SendNotification($"Your Order Of {amount}$ has been confirmed!");
   }

}