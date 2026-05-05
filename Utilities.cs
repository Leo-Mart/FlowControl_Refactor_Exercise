using System;
using System.Collections.Generic;
using System.Text;

namespace Ovn2_FlowControl
{
    internal class Utilities
    {
        public static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();
        }

    }
}
