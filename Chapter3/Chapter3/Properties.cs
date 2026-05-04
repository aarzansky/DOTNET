using System;
using System.Collections.Generic;
using System.Text;
/* 
 * Properties are members of a class that provides a flexible mechanism to read, write, or compute the value
 * They are like "smart-field" - a combination of a variable with optional logic to control access 
 * 
 * Why use Properties?
 * Encapsulation protects field while allowing controlled access.
 * 
 * Validation: Add logic to get or set values
 * Abstraction: HIdes internal implementation details
 */
namespace Chapter3
{
    class PropertiesExample 
    {
        private string name; // Private variable

        public string Name
        {
            get { return name; }
            set { name = value; }
        }
    }

    internal class Properties
    {
        static void Main()
        {
           PropertiesExample obj1 = new PropertiesExample();
            obj1.Name = "Aarzan";
            Console.WriteLine("Name: " + obj1.Name);
        }
    }
}
