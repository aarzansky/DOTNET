using System;
using System.Collections.Generic;
using System.Text;
/*
    - An interface looks like a class but has no implementation
    - Contians only declaration of ecents, indexers, methods and properties
    - The inherited class or struct must provide an implementation for each interface member declared
    - Like a class, an interface can have methods and properties but the methods declared are abstract by default
    - An interface is like a contract that defines what a class should be. but not how it should do it
 */
namespace Chapter3
{
    interface IAnimal
    {
        void speak(); //only method signature, no implementation
    }

    class Dog : IAnimal
    {
        public void speak()
        {
            Console.WriteLine("Bhau bhau");
        }
    }

    class Cat : IAnimal
    { 
        public void speak()
        {
            Console.WriteLine("Meow Meow");
        }
    }
    class Interface
    {
        static void Main(  ) {
            IAnimal d1 = new Dog();
            IAnimal c1 = new Cat();
            d1.speak();
            c1.speak();
        }
       
    }
}
