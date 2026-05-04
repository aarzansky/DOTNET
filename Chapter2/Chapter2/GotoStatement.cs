using System;
using System.Collections.Generic;
using System.Text;

namespace Chapter2
{
    class GotoStatement
    {
        static void Main()
        {
            /* transfer the flow of the statements to a labelled statement in the program
             */
            Console.WriteLine("!st Statement:");
            goto label1;

            Console.WriteLine("2nd Statement");
        label1:
            Console.WriteLine("3rd Statement");
            Console.WriteLine("End of the Main method");
        }
    }
}
