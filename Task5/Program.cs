namespace Task5
{
    // Define the record here
    public record Book(string title, string author, double price);
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the day: ");
            string day = Console.ReadLine()!;

            if (day == "Friday" || day == "Saturday")
            {
                Console.WriteLine("It is: Weekend");
            }
            else
            {
                Console.WriteLine("It is: Weekday");
            }
            
            Book book1 = new Book("khana pugos dina pugos", "rabindra mishra", 500);

            
            Book book2 = book1 with { title = "malala", price = 750 };

            
            Console.WriteLine("First Book: " + book1);

           
            var (title, author, price) = book2;

    
            Console.WriteLine("Second Book Details:");
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Author: " + author);
            Console.WriteLine("Price: " + price);
        }
    }
}
