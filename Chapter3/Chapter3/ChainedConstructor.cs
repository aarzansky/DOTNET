using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
/*Chained Constructor
 * 
 */
namespace Chapter3
{
    class ChainExampleClass
    {
        public string Name;
        public int Age;
        public string Address;
        
        public ChainExampleClass(string name, int age)
        {
            Name = name;
            Age = age;
            Console.WriteLine($"Constructor with 2 parameters called Name: {name} and Age: {age}");
        }

        public ChainExampleClass(string name) : this(name, 100)
        {
            //Chained Coonstructor
            Console.WriteLine($"Single parameter constructor called. Name: {name}");
        }

        public ChainExampleClass(string address,string name): this("Rajesh Hamal")
        {
            Console.WriteLine($"New Constructor Called. Address: {address} and Name: {name}");
        }
    }
    internal class ChainedConstructor
    {
        static void Main()
        {
            ChainExampleClass obj2 = new ChainExampleClass("Patan","Aarzan");
        }
    }
}
