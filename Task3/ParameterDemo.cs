using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    public class ParameterDemo
    {
        public void Increase(ref int number)
        {
            number = number + 10;
        }

        public void GetFullName(out string fullname)
        {
            fullname = "sanjana bhattarai";  
        }

        public int SumAll(params int[] numbers)
        {
            int sum = 0;

            foreach (int n in numbers)
            {
                sum += n;
            }

            return sum;
        }
    }
}
