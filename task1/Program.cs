namespace task1;
class Program
{
    static void Main(string[] args)
    {
        Rectangle rectangle = new Rectangle();
        rectangle.Length = 5.0;
        rectangle.Breadth = 3.0;

        Console.WriteLine(rectangle.ShowDetails());
        Console.WriteLine($"Area: {rectangle.GetArea()}");
        Console.WriteLine($"Perimeter: {rectangle.GetPerimeter()}");
    }
}