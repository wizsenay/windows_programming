using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex04_AddingException
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""
                
                -----------------[Exercies 4]------------------
                This program it throwing exception IndexOutOfRengeException.

                static void Main(String[] args)
                {
                    string[] list  = new string[5];
                    list[0] = "Sunday";
                    list[1] = "Monday";
                    list[2] = "Tuesday";
                    list[3] = "Wednesday";
                    list[4] = "Thursday";

                    for (int i = 0; i <= 5; i++)
                    {
                        Console.WriteLine(list[i].ToString());
                    }
                    Console.ReadLine();
                }
                """);
        }

        public static void addException()
        {
            string[] list = new string[5];
            list[0] = "Sunday";
            list[1] = "Monday";
            list[2] = "Tuesday";
            list[3] = "Wednesday";
            list[4] = "Thursday";

            try
            {
                for (int i = 0; i <= 5; i++)
                {
                    Console.WriteLine(list[i].ToString());
                }                
            }
            catch (IndexOutOfRangeException e)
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
