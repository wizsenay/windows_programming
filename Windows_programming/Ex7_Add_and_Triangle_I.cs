using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex7_Add_and_Triangle_I
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies7]------------------
                1. Write a program to add all the numbers from x to y?

                2. Write a C# program to display a perpendicular isosceles triangle of stars.
                            *
                          * *
                        * * *
                      * * * *
                    * * * * *

                """);
        }

        public static  void addInterval()
        {
            Console.WriteLine("""
                ------------[1. add b/n given interval]----------
                This program will add all integer numbers b/n the given 2 numbers(including the two numbers). for example:-
                    addInterval(10, 15) => 10 + 11 + 12 + 13 + 14 + 15
                """);
                
            Console.Write("Enter the First Number: ");
            int interval1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the Second Number: ");
            int interval2 = int.Parse(Console.ReadLine());

            int j, k, sum=0;

            if (interval1 <= interval2)
            {
                j = interval1;
                k = interval2;
            }
            else
            {
                j = interval2;
                k = interval1;
            }

            for (int i = j; i <= k; i++)
            {
                sum += i;
            }
            Console.WriteLine($"the sum of the number b/n {interval1} and {interval2} is {sum}");
        }

        public static void printStar()
        {
            Console.WriteLine("""
                ------------[2.print star in triagle format]----------
                program to display a perpendicular isosceles triangle of stars.
                """);

            for (int i = 0; i < 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    if(i + j < 5)
                        Console.Write(" ");
                    else
                        Console.Write("*");
                }
                Console.WriteLine();
            }
        }



    }
}
