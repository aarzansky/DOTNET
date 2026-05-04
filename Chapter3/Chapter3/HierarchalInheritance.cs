using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
    /*Hierarchical Inheritance
     * Inherits from one base class to multiple base classes
     */
    class Account
    {
        public String AccountNum { get; set; }
        public double Amount { get; set; }
        public void ShowAccount()
        {
            Console.WriteLine($"{AccountNum} has the balance of: {Amount}");
        }
    }
    class SavingsAccount : Account
    {
        public void ShowAccount()
        {
            Console.WriteLine($"{AccountNum} has the balance of: {Amount*0.5}");
        }
    }

    class CurrentAccount : Account
    {
        public void ShowAccount()
        {
            Console.WriteLine($"{AccountNum} has the balance of: {Amount*0.6}");
        }

    }
    class HierarchalInheritance
    {
        public static void Main()
        {
            SavingsAccount sa = new SavingsAccount();
            CurrentAccount ca = new CurrentAccount();
            sa.Amount = 1000;
            sa.AccountNum = "0986622";
            ca.Amount = 2000;
            ca.AccountNum = "09872637";
            sa.ShowAccount();
            ca.ShowAccount();
        }
    }
}


