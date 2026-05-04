using System;
using System.Collections.Generic;
using System.Text;

/*Static Constructor
 * Used to intitialise static member
 * Called only once per class, before any object is created
 * No parameters and no access modifier (always private)
 */
namespace Chapter3
{
    class StaticExampleClass
    {
        static int count=1;

        static StaticExampleClass()
        {
            Console.WriteLine("Static constructor called. Value of count: " + count);
            count++;
        }
    }
    internal class StaticConstructor
    {
        static void Main()
        {
            StaticExampleClass obj1 = new StaticExampleClass();
            StaticExampleClass obj2 = new StaticExampleClass();
            StaticExampleClass obj3 = new StaticExampleClass();
            StaticExampleClass obj4 = new StaticExampleClass();

        }
    }
}
