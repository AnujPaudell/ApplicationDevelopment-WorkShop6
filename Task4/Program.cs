namespace Task4;

class Program
{
      static void Main(string[] args)
    {
       
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        var squared = numbers.Select(n => n * n).ToList();

        Console.WriteLine("Squared Numbers:");
        squared.ForEach(n => Console.WriteLine(n));

        
        List<Book> books = new List<Book>
        {
            new Book("C# Mastery", 850),
            new Book("Data Structures", 1200),
            new Book("AI & ML Guide", 1800),
            new Book("Basic Networking", 950)
        };

        var premiumBooks = books.Where(b => b.Price > 1000).ToList();

        Console.WriteLine("\nPremium Books (Price > 1000):");
        premiumBooks.ForEach(b => Console.WriteLine($"{b.Title} - Rs.{b.Price}"));


        List<Student> students = new List<Student>
        {
            new Student("Anuj"),
            new Student("Samba"),
            new Student("Derek"),
            new Student("Dustin"),
            new Student("Tammy"),
            new Student("Joly"),
            new Student("Holly"),
            new Student("Cena"),
            new Student("Mukesh"),
            new Student("Jumanji")
        };

        var sortedStudents = students.OrderBy(s => s.Name).ToList();

        Console.WriteLine("\nStudents Sorted Alphabetically:");
        sortedStudents.ForEach(s => Console.WriteLine(s.Name));
    }
}