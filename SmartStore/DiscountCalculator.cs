namespace SmartStore;
public class DiscountCalculator
{
    public double CalculateFinalPrice(double price, double discountAmount)
    {
        double totalPrice = price - discountAmount;
        return totalPrice;
    }

    public double CalculateFinalPrice(double price, int discountPercent)
    {
        double discountAmount = (price * discountPercent)/100;
        double totalPrice = price - discountAmount;
        return totalPrice;
    }
}