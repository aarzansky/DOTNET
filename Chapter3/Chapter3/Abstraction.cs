using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
    /*Abstraction
     *Involves hiding of complex implementation detail and show only essential features of an object
     *
     *Abstract Class
     *A class that cannot be instantiated instead only its concrete sub class can be instantiated
     *It is designed to be a base class
     *
     *Abstract members
     *An abstract method is a method without a body
     *An implementation of an abstract method is done by the derived class
     *When the derived class inherits the abstract method, it must override the abstract method
     */
    public abstract class ShapeClass
    {
        public abstract double GetArea();
        public abstract double GetPerimeter();

        public void Display()
        {
            Console.WriteLine("Area: " + GetArea());
            Console.WriteLine("Perimeter: " + GetPerimeter());
        }
    }
    public class CircleClass : ShapeClass
    {
        public double Radius { get; set; }
        public CircleClass(double radius)
            {
            Radius = radius;
            }
        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double GetPerimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

    public class RectangleClass : ShapeClass
    {
        public double Length{get; set; }
        public double Breadth { get; set; }
        public RectangleClass(double length, double breadth)
        {
            Length = length;
            Breadth = breadth;
        }
        public override double GetArea()
        {
            return Length*Breadth;
        }

        public override double GetPerimeter()
        {
            return 2*(Length+Breadth);
        }
    }
    internal class Abstraction
    {
        public static void Main()
        {
            ShapeClass c1 = new CircleClass(2);  
            c1.Display();
            ShapeClass r1 = new RectangleClass(10, 20);
            r1.Display();
        }
    }
}
