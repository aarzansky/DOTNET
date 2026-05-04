using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
    public class Delivery
    {
        public int charge;
        public virtual void CalculateCharge()
        {
            Console.WriteLine("The charge is " + charge);
        }
    }

    public class BikeDelivery: Delivery
        {
        public override void CalculateCharge()
        {
            Console.WriteLine("The charge for bike delivery is: "+ charge);
        }
    }

    public class CarDelivery : Delivery 
    { 
        public override void CalculateCharge()
        {
            Console.WriteLine("The charge for car delivery is: " + charge);
        }
    }

    internal class PolymorphismSetA
    {
        public static void Main()
        {
            Delivery bd = new BikeDelivery();
            Delivery cd = new CarDelivery();
            bd.charge = 50;
            cd.charge = 100;
            bd.CalculateCharge();
            cd.CalculateCharge();
        }
    }
}
