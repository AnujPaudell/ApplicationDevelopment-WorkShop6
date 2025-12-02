namespace Task_6;

public class Tour
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }

    public Tour(string customerName, string destination, double price, int duration, bool isInternational)
    {
        CustomerName = customerName;
        Destination = destination;
        Price = price;
        DurationInDay = duration;
        IsInternational = isInternational;
    }
}