using System;
using System.Collections.Generic;
using System.Text;
/*Multiple Inheritance
 * By default C# does not allow classes to use Multiple inheritance but allows it via Interface
 */
namespace Chapter3
{
    interface IReader
    {
        void Read();
    }

    interface IWriter
    {
        void Write();
    }

    class FileHandler: IReader, IWriter
    {
        public void Read()
        {
            Console.WriteLine("Reading from file...");
        }

        public void Write()
        {
            Console.WriteLine("Writing to file...");
        }
    }
    class MultipleInheritance
    {
        public static void Main()
        {
            FileHandler fh = new FileHandler();
            fh.Write();
            fh.Read();  
        }
    }
}
