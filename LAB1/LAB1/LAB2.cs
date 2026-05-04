using System;
using System.Collections.Generic;
using System.Text;

namespace LAB1
{
    internal class LAB2
    {
        static void Main()
        {
            Console.WriteLine("Welcome to Calculator");

            while (0)
            {
                Console.WriteLine("Enter 2 numbers to perform operations on");
                Console.WriteLine("Enter the first number");
                string s1 = Console.ReadLine() ?? "";
                int n1 = Convert.ToInt32(value);

                Console.WriteLine("Enter the second number");
                string s2 = Console.ReadLine() ?? "";
                int n2 = Convert.ToInt32(value);

                Console.WriteLine("What operation do you want to perform? \n" +
                    "1 for Addition \n 2 for Subtraction \n 3 for Multiplication \n 4 for Division \n 5 to Exit");
                string s3-Console.ReadLine();
                int choice = Convert.ToInt32(s3);

                switch (choice)
                {
                    case 1:
                        {
                            int sum = n1 + n2;
                            Console.WriteLine("The sum is" + sum);
                        }
                    case 2:
                        {
                            int diff = n1 - n2;
                            Console.WriteLine("The difference is" + sum);
                        }
                    case 3:
                        {
                            int diff = n1 - n2;
                            Console.WriteLine("The product is" + sum);
                        }
                    case 4:
                        {
                            int diff = n1 - n2;
                            Console.WriteLine("The quotient is" + sum);
                        }
                    case 5:
                        {
                            Console.WriteLine("Exiting");
                        }
                    default:
                        {
                            Console.WriteLine("Invalid Input");
                            return 0;
                        }
                }
            }
        }
    }
}
