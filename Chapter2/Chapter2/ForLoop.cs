using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class ForLoop
    {
        /*For Loop
         * Most common type of looping in C#
         * If we know the number of times, we want to execute some set of statements. then we usen for loop
         * Also knownn as counter loop
         * Syntax:
         * for(initialization;condition;iterator)
         * {
         *      statements
         * }
         */
        static void Main()
        {
            int j=1,i=1;
            for(i=0;i<5;i++) 
            {
                Console.WriteLine("Outer Loop:"+ i);
                Console.WriteLine("-------------------");
                for(j=0;j<5;j++)
                {
                    Console.WriteLine("Inner Loop:" + j);
                }
                Console.WriteLine("-------------------");
            }

            for (i = 5; i >= 1; i--)
            { 
                for (j = 1; j <= i ; j++)
                {
                    Console.Write("*");
                }
                Console.Write("\n");
            }
        }

    }
}
