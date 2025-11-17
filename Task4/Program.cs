namespace Task4
{
    public class Program
    {
       public  static void Main(string[] args)
        {
            // Object 1: default constructor
            Player p1 = new Player();
            Console.WriteLine(p1.playerName);
            Console.WriteLine(p1.level);
            Console.WriteLine(p1.health);

            // Object 2: parameterized constructor
            Player p2 = new Player("Arjun", 5, 100);
            Console.WriteLine(p2.playerName);
            Console.WriteLine(p2.level);
            Console.WriteLine(p2.health);
        }
    }
}
