using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    internal class ContinueStatement
    {

        static void Main()
        {
            for (int i = 1; i <= 10; i++)
            {
                if (i == 5)
                {
                    continue;
                }
                Console.WriteLine($"No. {i}");
            }
            Console.WriteLine("Out of loop");
        }
    }
   }
