
using Ovn2_FlowControl;
using System;

namespace FlowControl
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {

                Menu.DisplayMainMenu();

                string? input = Console.ReadLine();

                switch (input)
                {
                    case "0":
                        running = false;
                        Console.WriteLine("Programmet avslutas.");
                        break;

                    case "1":
                        Cinema.UngdomEllerPensionar();
                        break;

                    case "2":
                        Cinema.PrisForSallskap();
                        break;

                    case "3":
                        StringManipulation.UpprepaTioGanger();
                        break;

                    case "4":
                        StringManipulation.DetTredjeOrdet();
                        break;

                    default:
                        Utilities.PrintError("Felaktig input, välj 0-4.");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}

