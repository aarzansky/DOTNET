using System;
using System.Collections.Generic;
using System.Text;

namespace LAB_1
{
    internal class LAB
    {
        static void Main()
        {
            int n = Console.Read();
            Console.Write("Numbers have been listed Horizontally");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Number: {i}");
            }

            Console.Write("Numbers have been listed vertically");
            for(int i=0;i<n;i++)
            {
                Console.WriteLine($"Number: {i}");
            }
        }
    }
}
