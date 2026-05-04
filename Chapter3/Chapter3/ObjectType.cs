using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
    /*
        The object type
        Object is the ultimate base class for all types
        Amy type can be usercast to object 
    its the base type from which all other types (both value and reference type) derive from

    vakue type
    Numeric type (int, float, double) Boolean, Char, Short
    
    Reference Type
    String, classes, Interface, Array

        Object
          ||
          \/
       ========
     ||   ||  ||
     \/   \/  \/
    int  float class
     
     Boxing and Unboxing
        Boxing and unboxing is the process of converting between value types and referenfce types

    Boxing
    Converting a value type(int, char, double, etc) to an object type
    When a value type is boxed, it is wrapped in an instance of system object and placed on the heap rather than stack where value types are usually stored in

    Example:
    int value=1123;
    object boxedvaalue= value;
    Console.WriteLine(boxedvalue);

    Unboxing
    Extracting the value type from the object type that was previously boxed 
    This includes casting object back to the original 

    Example:
    onject boxedvalue = 123;
    int value = (int) boxedvalue;
    Console.WriteLine(value);
     */
    internal class ObjectType
    {
        public static void Main()
        {

        }
    }
}
