using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex05_AddingException2
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""
                
                -----------------[Exercies 5]------------------
                This program it throwing OverflowException.

                static void Main(String[] args)
                {
                    int num1, num2;
                    byte result;

                    num1 = 30;
                    num2 = 60;
                    result = Convert.ToByte(num1 * num2);
                    Console.WriteLine("{0} x {1} = {2}", num1, num2, result);
                    Console.ReadLine();
                }
                """);
        }

        public static void addException()
        {
            int num1, num2;
            byte result;

            num1 = 30;
            num2 = 60;
            try
            {
                result = Convert.ToByte(num1 * num2);
                Console.WriteLine("{0} x {1} = {2}", num1, num2, result);
                Console.ReadLine();
            }
            catch (OverflowException e)
            {
                Console.WriteLine($"""
                    ============================
                    There is an Exception: {e.Message}
                    ...lets catch it and handll it
                    ...on progress
                    ...catch sucessfuly
                    ...handlling it sucessfuly

                    congra the problem is resolved :)
                    ===========================
                    """);
            }
            Console.WriteLine("\n\nAfter the exception, the program is continued");

        }
    }
}
