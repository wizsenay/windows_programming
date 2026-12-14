using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex17_Sum_of_Digits
    {
        static int[] digits = new int[100];
        static int digitLen = 0;
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies17 - SUM OF ITS DIGITS]------------------               
                
                Digits sum
                    Given a non-negative number, write a method that returns sum of its digits.
                
                Expected input and output
                    DigitsSum(5434) -> 16 
                    DigitsSum(904861) -> 28
                
                """);
        }

        public static int DigitsSum(int num)
        {
            int len = num.ToString().Length;

            int rem, sum=0;

            for (int i = 1; i <= len; i++)
            {
                rem = num % 10;
                num = num / 10;

                sum += rem;
                digits[i-1] = rem;
                digitLen++;
            }
            return sum;
        }

        public static void display()
        {
            Console.Write("Enter a Number: ");
            int num = int.Parse(Console.ReadLine());
            int result = DigitsSum(num);
            for (int i = 0; i < digitLen-1; i++)
            {
                Console.Write($"{digits[i]} + ");
            }

            Console.WriteLine($"{digits[digitLen-1]} = {result}");
            
        }
    }
}
