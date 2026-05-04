using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class ExplicitCasting
    {
        static void Main()
        {
            //double to integer
            double num = 7.7798;
            int integerNum = (int)num;

            Console.WriteLine("Interger: " + integerNum);
            Console.WriteLine("Double: " + num);

            //string to integer
            string strNum = "50";
            int newNum = Convert.ToInt32(strNum);

            int anotherNum = 80;
            String strNum2 = anotherNum.ToString();

            Console.WriteLine("String to Integer: " + anotherNum);
            Console.WriteLine("Integer to String: " + strNum2);

            char letter1 = 'a';
            int value1 = (int)letter1;

            Console.WriteLine("Character:" + letter1);
            Console.WriteLine("Value:" + value1);

            char letter2 = '2';
            int value2 = (int)letter2;

            Console.WriteLine("Character:" + letter2);
            Console.WriteLine("Value:" + value2);



        }
    }
}
