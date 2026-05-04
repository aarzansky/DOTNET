using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class DataType
    {
        static void Main(string[] args)
        {
            int myNum = 7;
            double myDoubleNum = 7.77;
            char myChar = 'A';
            string name = "Aarzan";
            bool myBool = false;
            long myLongNum = 9999999999L;
            float myFloatNum = 756.345F;

            //Exponents i.e. Scientific Notation 
            double mySciNum = 35E3; //35*10^(3) i.e. 35000 
            double mySciNum2 = 12E-4; //12*10^(-4) i.e. 0.0012
            
            /*Constant Variables */
            const int constNum = 9;

            //Printing all the data types
            Console.WriteLine("Integer: " + myNum);
            Console.WriteLine("Double: " + myDoubleNum);
            Console.WriteLine("Character: " + myChar);
            Console.WriteLine("String:" + name);
            Console.WriteLine("Boolean: " + myBool);
            Console.WriteLine("Long: " + myLongNum);
            Console.WriteLine("Float:" + myFloatNum);
            Console.WriteLine("Scientific1: " + mySciNum);
            Console.WriteLine("Scientific2: " + mySciNum2);
            Console.WriteLine("Constant: " + constNum);
        }

        /* Type Casting
         * Implicit(Automatic)
         * Converting a small type to large type
         * char->int->long->float->double
         * Explicit(Manual)
         * Just the opposite
         */
    }

}
