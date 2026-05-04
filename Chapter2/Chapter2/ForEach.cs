using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class ForEach
    {
        /*
         * Does not include initialization, termination and increment/decrement
         * Uses collection to take value one by one then process it
         */
        static void Main()
        {
            //Using For Loop
            string[] names = { "BMW", "Volvo", "Mercedes", "Tata" };
            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine(names[i]);
            }
            //Using ForEach Loop
            int[] intArray = { 1, 2, 3, 4, 5, 6, 7 };
            foreach(String car in names)
            {
                Console.WriteLine(car);
            }
        }
       
    }
}
