using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
    class Employee
    {
        public string Name { get; set; }
        public float Salary { get; set; }

        public void Work()
        {
            Console.WriteLine($"{Name} is working");
            Console.WriteLine($"{Salary} is the base Salary\n");
        }
    }

    class Manager : Employee
    {
        public void ManageTeam()
        {
            Console.WriteLine($"{Name} is managing the team");
            Console.WriteLine($"Salary of the Manager: {Salary * 2}\n");
        }
    }

    class SeniorManager: Manager
    {
        public void MakeStrategy()
        {
            Console.WriteLine($"{Name} is making planning strategy");
            Console.WriteLine($"Salary of the Senior Manager: {Salary * 3}\n");
        }
    }

    internal class MultilevelInheritance
    {
        public static void Main()
        {
            SeniorManager sm = new SeniorManager();
            sm.Name = "Kurt";
            sm.Salary = 10000;
            sm.Work();
            sm.ManageTeam();
            sm.MakeStrategy();
        }
    }
}
