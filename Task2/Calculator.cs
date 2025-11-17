using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public  class Calculator
    {
        // Method 1: void method
        public void PrintWelcome()
        {
            Console.WriteLine("Welcome to the Calculator");
        }

        // Method 2: returns addition
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // Method 3: optional parameter
        public int Multiply(int num1, int num2 = 1)
        {
            return num1 * num2;
        }
    }
}
