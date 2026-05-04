using System;
using System.Collections.Generic;
using System.Text;
/* 1. Single Inheritance 
 * One derived class inherits from one base class(vehicle => car)
 * 
 * 2. Multi level Inheritance
 * A class inherits from a derived class (grandparent => parent => child)
 * 
 * 
 */
namespace Chapter3
{
    class Vehicle
    {
        public string Name { get; set; }

        public void VehicleSound()
        {
            Console.WriteLine($"{Name} is working");
        }
    }

    class Car : Vehicle
    {
        public void CarSound()
        {
            Console.WriteLine($"{Name} is managing the team");
        }
    }
    internal class SingleInheritance
    {
        public static void Main()
        {
            Car c1 = new Car();
            c1.Name = "Volvo";
            c1.CarSound();
            c1.VehicleSound();
        }
        
    }

   
}
