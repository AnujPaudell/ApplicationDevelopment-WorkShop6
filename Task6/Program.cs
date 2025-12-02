using System;
using System.Linq;
using System.Collections.Generic;
using Task_6;

public class Program 
{
    static void Main()
    {
        List<Tour> tours = new List<Tour>
        {
            new Tour("Flyn",  "Canada", 15000, 5, true),
            new Tour("Diana",   "USA",   8000, 3, false),
            new Tour("Ron",  "Saudi",    45000, 6, true),
            new Tour("Harry", "Singapore",  12000, 4, false),
            new Tour("Erica", "UK",     150000, 10, true)
        };

        
        var filtered = tours
            .Where(t => t.Price > 10000 && t.DurationInDay > 4);

       
        var projected = filtered
            .Select(t => new
            {
                t.CustomerName,
                t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                t.Price
            });

        
        var sorted = projected
            .OrderBy(t => t.Category)         
            .ThenBy(t => t.Price);            

       
        Console.WriteLine("=== Tour Summary Report ===\n");

        foreach (var item in sorted)
        {
            Console.WriteLine($"Customer     : {item.CustomerName}");
            Console.WriteLine($"Destination  : {item.Destination}");
            Console.WriteLine($"Category     : {item.Category}");
            Console.WriteLine($"Price        : Rs. {item.Price}");
            Console.WriteLine("---------------------------------------");
        }
    }
}