class Program
{
    static void Main()
    {
        int[] numbers = {1, 15, 8, 12, 19, 20, 3, 18, 7 };

        Console.WriteLine("Even Numbers:");
        ProcessNumbers(numbers, n => n % 2 == 0);

        Console.WriteLine("\nOdd Numbers :");
        ProcessNumbers(numbers, n => n > 10);
    }

    public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int n in numbers)
        {
            if (condition(n))
                Console.WriteLine(n);
        }
    }
}