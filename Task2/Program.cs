namespace Task2;
class Program
{
    
    static void Main(string[] args)
    {
        DelegateExample delegateExample = new DelegateExample();
        DelegateExample.Calaculate calculate;
        calculate = delegateExample.Add;
        Console.WriteLine("Addition: " + calculate(10, 5));
        calculate = delegateExample.Subtract;
        Console.WriteLine("Subtraction: " + calculate(10, 5));
        DelegateExample.DiscountStrategy discountStrategy;
        double price = 100.0;
        discountStrategy = delegateExample.NoDiscount;
        Console.WriteLine("No Discount: " + delegateExample.CalculateFinalPrice(price, discountStrategy));
        discountStrategy = delegateExample.SeasonalDiscount;
        Console.WriteLine("Seasonal Discount: " + delegateExample.CalculateFinalPrice(price, discountStrategy));
        discountStrategy = delegateExample.FestiveDiscount;
        Console.WriteLine("Festive Discount: " + delegateExample.CalculateFinalPrice(price, discountStrategy));
        Console.WriteLine("Final Price: " + delegateExample.CalculateFinalPrice(price, discountStrategy));
        Console.WriteLine("Final Price With 30% discount: " + delegateExample.CalculateFinalPrice(price, price=> price - (price * 0.3)));
    }
}