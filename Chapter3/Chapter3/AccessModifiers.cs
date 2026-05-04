using System;
using System.Collections.Generic;
using System.Text;

/*
 * Access Modifiers
 * Modifiers control how classes, methods and variables behave and how they can be accessed
 * Types: public (classless) 
 *        private  (class)
 *        protected (in inheritance and in multiple classes)
 *        internal (project level)
 */

namespace Chapter3
{
    public class ModifierExample()
    {
        public string Name;
        private int Age;
        public void SetName(string name)
        {
            this.Name = name;
        }

        public void SetAge(int age)
        {
            this.Age = age;
        }

        public int GetAge()
        {
            return Age;
        }

    }

    internal class AccessModifiers
    {
        public static void Main()
        {
            ModifierExample obj1 = new ModifierExample();
            obj1.SetName("Aarzan");
            obj1.SetAge(12);
            Console.WriteLine("Name: " + obj1.Name + "\nAge: " + obj1.GetAge());
        }
    }
}
