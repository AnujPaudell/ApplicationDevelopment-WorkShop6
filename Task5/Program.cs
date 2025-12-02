using System;
using System.Linq;
using System.Collections.Generic;

namespace Task5;

class Program
{
    static void Main(string[] args)
    {
    

        List<CashierSales> salesList = new List<CashierSales>
        {
            new CashierSales("Ram", 5000),
            new CashierSales("Sita", 7200),
            new CashierSales("Hari", 4300),
            new CashierSales("Rita", 6500)
        };

        int totalCashiers = salesList.Count();
        double totalSales = salesList.Sum(s => s.Sales);
        double highestSale = salesList.Max(s => s.Sales);
        double lowestSale = salesList.Min(s => s.Sales);
        double avgSale = salesList.Average(s => s.Sales);

        Console.WriteLine("=== Aggregation Results ===");
        Console.WriteLine("Total Cashiers: " + totalCashiers);
        Console.WriteLine("Total Sales: " + totalSales);
        Console.WriteLine("Highest Sale: " + highestSale);
        Console.WriteLine("Lowest Sale: " + lowestSale);
        Console.WriteLine("Average Sale: " + avgSale);

        

        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant("Aashish", 19),
            new Applicant("Rina", 17),
            new Applicant("Prakash", 21),
            new Applicant("Suman", 16)
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("\n=== Applicant Checks ===");
        Console.WriteLine("Any applicant under 18? " + anyUnder18);
        Console.WriteLine("Are all applicants above 16? " + allAbove16);

        
        List<Music> songs = new List<Music>
        {
            new Music("Song A", 150),
            new Music("Song B", 240),
            new Music("Song C", 320),
            new Music("Song D", 500)
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();

        var firstAbove4min = songs.First(s => s.Duration > 240);  

        var safeLongSong = songs.FirstOrDefault(s => s.Duration > 600); 

        Console.WriteLine("\n=== Music Results ===");
        Console.WriteLine("First Song: " + firstSong.Title);
        Console.WriteLine("Last Song: " + lastSong.Title);
        Console.WriteLine("First Song Above 4 Min: " + firstAbove4min.Title);

        Console.WriteLine("First Song Above 10 Min (Safe): " +
            (safeLongSong != null ? safeLongSong.Title : "No song found"));
    }
}