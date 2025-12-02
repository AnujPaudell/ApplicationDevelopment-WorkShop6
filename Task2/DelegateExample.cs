using System;

namespace Task2;

public class DelegateExample
{
    public delegate int Calaculate(int a, int b);
    public delegate double DiscountStrategy(double price);
    public  int Add(int a, int b) => a + b;
    public  int Subtract(int a, int b) => a - b;
    public  double SeasonalDiscount(double price) => price -(price * 0.1);
    public  double FestiveDiscount(double price) => price -(price *0.2);
    public  double NoDiscount(double price) => price;
    public double CalculateFinalPrice(double price, DiscountStrategy discountStrategy) => discountStrategy(price);
}