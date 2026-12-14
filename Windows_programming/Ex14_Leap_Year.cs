using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex14_Leap_Year
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies14 - IF YEAR IS LEAP]------------------               
                
                Given a year as integer, write a method that checks if year is leap.
                
                Expected input and output
                    IfYearIsLeap(2016) -> true 
                    IfYearIsLeap(2018) -> false
                
                
                """);
        }

        public static bool isYearIsLeap(int year)
        {
            if (year % 4 == 0)
            {
                if (year % 100 == 0)
                {
                    if (year % 400 == 0)
                        return true;
                    else
                        return false;
                }
                return true;
            }
            return false;

        }

        public static void display()
        {
            Console.Write("Enter the Year you want to check: ");
            int year = int.Parse(Console.ReadLine());

            Console.WriteLine($"{isYearIsLeap(year)}");
        }
    }
}
