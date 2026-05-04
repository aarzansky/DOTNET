using System;
using System.Collections.Generic;
using System.Text;

    /* Types of Constructors
     * 1. Default Constructor
     * 2. Parameterized Constructor
     * 3. Static Constructor
     * 4. Private Construtor
     * 5. Constructor Overloading
     * 6. Chained Constructor
     */
namespace Chapter3
{
    public class Book
    {
        public string name;
        public Book()
        {
            name = "ASOIAF"; //same thing as using this.name 
            //this.name = "ASOIAF";
            Console.WriteLine("The name of the book is " + name);

        }
    }
    class DefaultConstructor
    {
        static void Main()
        {
            Book book1 = new Book(); //Constructor called automatically
            Console.WriteLine($"Book: {book1.name}");
        }
    }
}
