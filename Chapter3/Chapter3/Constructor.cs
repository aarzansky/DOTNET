using System;
using System.Collections.Generic;
using System.Text;
/*Constructor
       * Special method of a class that is automatically called when an instance of a class is created
       * Used to initialize the objects data memeber and perform steup steps required when the object is created
       * 
       * Constructor does not have a return type
       * Name of constructor should be the same as class name
       * Unlike methods constructors are not considered members of the class
       * Automatically called when new instance of class is created
       */

namespace Chapter3
{
    class Animal
    {
        public string Name;

        public Animal()
        {
            Console.WriteLine("Bhau bhau"); //This is called autimatically 
        }

        public void CallAnimal()
        {
            Console.WriteLine("Calling animal: " + Name);
        }
    }
    class Constructor
    {
        static void Main()
        {
            Animal animalObj = new Animal();
            animalObj.Name = "Dog";
            animalObj.CallAnimal();
        }
    }
}
