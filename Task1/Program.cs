namespace Task1
{
    public  class Program
    {
        static void Main(string[] args)
        {
            // First object
            Student s1 = new Student();
            s1.name = "Asha";
            s1.age = 20;
            s1.city = "Kathmandu";

            // Second object
            Student s2 = new Student();
            s2.name = "Ramesh";
            s2.age = 21;
            s2.city = "Pokhara";

            // Display first object
            Console.WriteLine(s1.name);
            Console.WriteLine(s1.age);
            Console.WriteLine(s1.city);

            // Display second object
            Console.WriteLine(s2.name);
            Console.WriteLine(s2.age);
            Console.WriteLine(s2.city);

            // Display static field
            Console.WriteLine(Student.schoolName);
        }
    }
}
