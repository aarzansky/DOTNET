using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class IfStatement
    {
           static void Main()
        {
            Console.WriteLine("Enter a number");
            string value = Console.ReadLine() ?? "";
            int x = Convert.ToInt32(value);
            if (x < 5)
            {
                Console.WriteLine("X is less than 5");
            }
            else if(x>=6 && x<=12)
            {
                Console.WriteLine("X is equal or in between 6 and 12");
            }
            else
            {
                Console.WriteLine("X is greater than 12");
            }


        }
    }
}
