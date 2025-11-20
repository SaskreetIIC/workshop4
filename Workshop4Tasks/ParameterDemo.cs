using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop4Tasks
{
    internal class ParameterDemo
    {
        // Method 1: Increase by using ref
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Method 2: Assign full name using out
        public void GetFullName(out string fullname)
        {
            fullname = "Saskreet Bhattarai";  // assign your full name
        }

        // Method 3: Sum of all numbers using params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }

}
