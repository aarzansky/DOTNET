using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace LAB2
{
    internal class LAB2
    {
        static void Main()
        {
            char ch;

            Console.WriteLine("Welcome to Calculator");

            do
            {
                Console.WriteLine("Enter 2 numbers to perform operations on");
                Console.WriteLine();
                Console.WriteLine("Enter the first number");
                string s1 = Console.ReadLine() ?? "";
                int n1 = Convert.ToInt32(s1);

                Console.WriteLine("Enter the second number");
                string s2 = Console.ReadLine() ?? "";
                int n2 = Convert.ToInt32(s2);

                Console.WriteLine("What operation do you want to perform? \n" +
                    "1 for Addition \n 2 for Subtraction \n 3 for Multiplication \n 4 for Division \n 5 to Exit");
                string s3 = Console.ReadLine() ?? "";
                int choice = Convert.ToInt32(s3);
                switch (choice)
                {
                    case 1:
                        {
                            int sum = n1 + n2;
                            Console.WriteLine($"The sum of : {n1} and {n2}: " + sum);
                            break;
                        }
                    case 2:
                        {
                            int diff = n1 - n2;
                            Console.WriteLine($"The diff of{n1} and {n2}: " + diff);
                            break;
                        }
                    case 3:
                        {
                            int pro = n1 * n2;
                            Console.WriteLine($"The product of {n1} and {n2}: " + pro);
                            break;

                        }
                    case 4:
                        {
                            float div = (float) n1 / n2;
                            Console.WriteLine($"The division between {n1} and {n2}: " + div);
                            break;

                        }
                    case 5:
                        {
                            Console.WriteLine("Exiting");
                            return;
                        }
                    default:
                        {
                            Console.WriteLine("Invalid Input");
                            break;

                        }
                }
                Console.WriteLine("Do you want to continue?(Y/N)");
                int ans = Console.Read();
                Console.ReadLine();
                ch = (char)ans;
            } while (ch == 'Y' || ch == 'y');
            return;
        }
    }
}

//control statement hierarchy stuff add
