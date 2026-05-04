using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class PassByReference
    {
        static void Main()
        {
            int num = 10;
            Console.WriteLine("Before:" + num);
            MethodByReference(ref num);
            num = num - 10;
            Console.WriteLine($"After: {num}");
        }

        static void MethodByReference(ref int value)
        {
            value = value+ 70;
            Console.WriteLine("Inside: " + value);
        }
    }
}
