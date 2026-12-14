using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex06_FormatException
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""
                
                -----------------[Exercies 6: FormatExceptions]------------------
                Create a program that inputs miles driven and gallons used, and calculates miles per gallon. 
                
                The example should use exception handling to process the FormatExceptions that occur when converting the input strings to doubles. If invalid data is entered, display a message informing the user
                
                """);
        }

        public static void HandlleFormatExceptions()
        {
            try
            {
                Console.WriteLine("----[calculate mile per gallon]---");
                Console.Write("Enter The Miles You drive: ");
                double mile = double.Parse(Console.ReadLine());
                Console.Write("Enter Used Gallon: ");
                double gallon = double.Parse(Console.ReadLine());

                double milePerGallon = mile / gallon;

                Console.WriteLine($"You drive {milePerGallon} mile/gallon");
            }
            catch (FormatException e)
            {
                Console.WriteLine($"""
                    There is an execption: {e.Message}

                    You enter inviled input pleas try again.
                    """);
            }
        }
    }
}
