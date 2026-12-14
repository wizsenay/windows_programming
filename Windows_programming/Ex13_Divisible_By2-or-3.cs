using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex13_Divisible_By2_or_3
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies13 - DIVISIBLE BY 2 OR 3]------------------               
                Given two integers, write a method that returns their multiplication if they are both divisible by 2 or 3, otherwise returns their sum.
                
                Expected input and output
                    DivisibleBy2Or3(15, 30) -> 450 
                    DivisibleBy2Or3(2, 90) -> 180 
                    DivisibleBy2Or3(7, 12) -> 19
                
                """);
        }

        public static int DicisibleBy2Or3(int a, int b)
        {
            int result=-1;

            if ((a % 2 == 0 || a % 3 == 0) && (b % 2 == 0 || b % 3 == 0))
            {
                result = a * b;                
            }
            else
            {
                result = a + b;               
            }

            return result;
        }

        public static void Display()
        {
            Console.Write("Enter the first number: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int b = int.Parse(Console.ReadLine());

            int result = DicisibleBy2Or3(a, b);

            if ((a % 2 == 0 || a % 3 == 0) && (b % 2 == 0 || b % 3 == 0))
            {                
                Console.WriteLine($"{a} * {b} = {result}");
            }
            else
            {
                result = a + b;
                Console.WriteLine($"{a} + {b} = {result}");
            }
        }
    }
}
