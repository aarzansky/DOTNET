using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
    /*Destructor
     * Special method used to clean up resources before an object is 'destroyed'
     * In C#, destructors are rarely needed due to automatic garbage collection
     * Only class can have destructor not structs 
     * You cannot define parameters, access modifiers or  overload a destructor
     * Syntax:
     * ~ClassName()
     * {
     * 
     * }
     */
    class DestructorExample 
    { 
        public DestructorExample()
        {
            Console.WriteLine("Constructor called");
        }

        ~DestructorExample()
        {
            Console.WriteLine("Destructor called");
        }

    }

    internal class Destructor
    {
        static void Main()
        {
            DestructorExample obj1 = new DestructorExample();
            Console.WriteLine("Doing something");
        }
    }
}
