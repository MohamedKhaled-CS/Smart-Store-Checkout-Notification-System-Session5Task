using System.Net;

namespace SmartStore;
public class Program
{
    

    public static void Main()
    {
       PaymentMethod payment1 = new CreditCardPayment();
       INotifier notifier1 = new EmailNotifier();

       OrderCheckout order1 = new OrderCheckout(payment1, notifier1);

       order1.Checkout(1000);
    





       PaymentMethod payment2 = new WalletPayments();
       INotifier notifier2 = new SmsNotifier();

       OrderCheckout order2 = new OrderCheckout(payment2, notifier2);
       order2.Checkout(1500);
    }
}