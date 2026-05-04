using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    internal class JumpBreakStatement
    {
        static void Main()
        {
            for(int i = 1; i<= 10; i++)
            {
                Console.WriteLine($"No. {i}");
                if(i == 5)
                {
                    break;
                }
            }
            Console.WriteLine("Out of loop");
        }
    }
}
