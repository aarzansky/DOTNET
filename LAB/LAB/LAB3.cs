using System;
using System.Collections.Generic;
using System.Text;

namespace LAB2
{
    internal class LAB3
    {
        static void Main()
        {
            int product = 1;
            Console.WriteLine("Enter the number of loops");
            string s1 = Console.ReadLine() ?? "";
            int n = Convert.ToInt32(s1);
            for(int j = 1; j<=n; j++)
            {
                Console.Write($"\t {j} ");
            }
            Console.WriteLine();
            for (int j = 1; j <= n; j++)
            {
                Console.Write("==========");
            }
            Console.WriteLine();
            for (int i=1;i<=n;i++)
            {
                Console.Write($"{i}) \t");
                for (int j=1;j<=n;j++)
                {
                    product = i * j;
                    Console.Write($"{product} \t");
                }
                Console.WriteLine();
            }
        }

    }
}
