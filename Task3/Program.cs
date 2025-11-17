namespace Task3
{
    public class Program
    {
        static void Main(string[] args)
        {
            ParameterDemo p = new ParameterDemo();

            // 1. Call Increase()
            int value = 5;
            p.Increase(ref value);
            Console.WriteLine("After Increase: " + value);

            // 2. Call GetFullName()
            string fullName;
            p.GetFullName(out fullName);
            Console.WriteLine("Full Name: " + fullName);

            // 3. Call SumAll()
            int result = p.SumAll(2, 4, 6, 8);
            Console.WriteLine("Sum: " + result);

        }
    }
}
