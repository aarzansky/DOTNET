using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter3
{
        public class Man
        {
            public string name;
            public int age;
            public string nationality;

            public void Introduce()
            {
                Console.WriteLine($"Hello, my name is {name} and I am {age} years old and I am {nationality}");
            }
        }

        internal class Person
        {
            static void Main()
            {
                Man person1 = new Man();
                person1.name = "Ram Shrestha";
                person1.age = 25;
                person1.nationality = "Buddhist";

                person1.Introduce();
            }
        }
    }
