using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class IfExample
    {
        static void Main()
        {
            Console.WriteLine("Enter a number to get the corresponding day of the week");
            string value = Console.ReadLine() ?? "";
            int n = Convert.ToInt32(value);
            if(n == 1)
            {
                Console.WriteLine("Sunday");
            }
            else if(n == 2)
            {
                Console.WriteLine("Monday");
            }
            else if (n == 3)
            {
                Console.WriteLine("Tuesday");
            }
            else if (n == 4)
            {
                Console.WriteLine("Wednesday");
            }
            else if (n == 5)
            {
                Console.WriteLine("Thursday");
            }
            else if (n == 6)
            {
                Console.WriteLine("Friday");
            }
            else if (n == 7)
            {
                Console.WriteLine("Saturday");
            }
            else
            {
                Console.Write("Invalid Input");
            }
        }
    }
}
