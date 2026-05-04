using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class PassingByValue
    {
        static void Main()
        {
            int num = 10;
            Console.WriteLine("Before:" + num);
            MethodByValue(num);
            Console.WriteLine($"After: {num}");
        }

        static void MethodByValue(int value)
        {
            value = 70;
            Console.WriteLine("Inside: " + value);
        }
    }
}
