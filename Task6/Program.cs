namespace Task6
{
    class Program
    {
        static void Main()
        {
            Console.Write("Enter marks: ");
            string marksInput = Console.ReadLine()!;

            Console.Write("Enter total: ");
            string totalInput = Console.ReadLine()!;

            
            bool isMarksValid = int.TryParse(marksInput, out int marks);
            bool isTotalValid = int.TryParse(totalInput, out int total);

            if (!isMarksValid || !isTotalValid || total == 0)
            {
                Console.WriteLine("Invalid input. Please enter valid numbers and total != 0.");
                return;
            }

            //  Breakpoint 1 
            // Inspect marks and total here before calculation

            // Wrong calculation 
            double wrongPercentage = marks / total * 100;
            Console.WriteLine("Wrong Percentage (integer division): " + wrongPercentage);

            //  Breakpoint 2
            // Inspect wrongPercentage here

            //  Correct calculation 
            double correctPercentage = (double)marks / total * 100;
            Console.WriteLine("Correct Percentage (floating-point division): " + correctPercentage);
        }
    }
}
