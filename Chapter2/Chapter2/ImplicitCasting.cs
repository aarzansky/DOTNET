using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class ImplicitCasting
    {
        static void Main()
        {
            int num = 10;
            double decimalNumber = num;
            Console.WriteLine("integer: " + num);
            Console.WriteLine("double: " + decimalNumber);
        }
    }
}
