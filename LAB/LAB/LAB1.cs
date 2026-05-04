using System;
using System.Collections.Generic;
using System.Text;

namespace LAB2
{
    internal class LAB1
    {
        static void Main()
        {
            Console.WriteLine("Welcome TO Lab 1");
            Console.WriteLine("Enter a character to find their corresponding ASCII value");
            int n = Console.Read();
            Console.ReadLine();
            char ch = (char)n;
            Console.WriteLine("The corresponding ASCII values ");
            Console.Write($"{ch} = {n}");

            Console.WriteLine();
            Console.WriteLine("Are you satisfied? Leave a review.");
            string review = Console.ReadLine();
            Console.Write($"Review: {review}");


        }

    }
}
