using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex8_Add_and_Triangle_II
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies8]------------------
                1. Calculate the sum of the integer numbers between 1 and 10
                
                2. Write a C# program to display a perpendicular isosceles triangle of stars.
                	*
                	* *
                	* * *
                	* * * *
                	* * * * *
                

                """);
        }

        public static void addInterval()
        {
            Console.Write($"""
                ------------[1. add b/n 1 and 10]----------
                1+2+3+4+5+6+7+8+9+10 = 
                """);
            int sum = 0;
            for (int i = 1; i <= 10; i++)
            {
                sum += i;
            }
            Console.Write(sum+"\n");
        }

        public static void printStar()
        {
            Console.WriteLine("""
                ------------[2.print star in triagle format]----------
                program to display a perpendicular isosceles triangle of stars.
                """);

            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= i; j++)
                {                    
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
