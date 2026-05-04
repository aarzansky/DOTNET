using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
    public abstract class Payment
    {
        public abstract void ProcessPayment();
    }

    public class CreditCardPayment: Payment
    {
        public override void ProcessPayment()
        {
            Console.WriteLine("I am paying through my credit card");
        }
    }

    public class UPIPayment : Payment 
    {
        public override void ProcessPayment()
        {
                Console.WriteLine($"I am paying though UPI?");
        }
    }

    internal class AbstractionSetB
    {
        public static void Main()
        {
            Payment p1 = new CreditCardPayment();
            Payment p2 = new UPIPayment();
            p1.ProcessPayment();
            p2.ProcessPayment();
        }
    }
}
