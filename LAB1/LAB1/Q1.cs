using System;
using System.Collections.Generic;
using System.Text;

namespace LAB1
    internal class Q1
    {
        static void Main()
        {
            Console.Write("Enter a character  of your choice for the corresponding ASCII value");
            int n1 = Console.Read();
            Console.ReadLine();
            char ch1 = (char)n1; 
            Console.WriteLine($"{ch1}={n1}");

            Console.WriteLine("Are you satisfied with the answer?");
            String review = Console.ReadLine();
            Console.Write("Review:");
            Console.Write($" {review}");

                        
        }

    }
}
