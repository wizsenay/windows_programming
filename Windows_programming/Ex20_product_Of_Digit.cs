using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex20_product_Of_Digit
    {
        static int[] digits = new int[100];
        static int digitLen = 0;
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies20 - PRODUCT OF ITS DIGITS]------------------               
                               
                Write a program to calculate product of digits of any number.

                Sample Output: 
                    Input a number: 3456 
                    The product of digits of 3456 is: 360

                
                """);
        }

        public static int DigitsProduct(int num)
        {
            int len = num.ToString().Length;

            int rem, pro = 1;

            for (int i = 1; i <= len; i++)
            {
                rem = num % 10;
                num = num / 10;

                pro *= rem;
                digits[i - 1] = rem;
                digitLen++;
            }
            return pro;
        }

        public static void display()
        {
            Console.Write("Input a Number: ");
            int num = int.Parse(Console.ReadLine());
            int result = DigitsProduct(num);
            for (int i = 0; i < digitLen - 1; i++)
            {
                Console.Write($"{digits[i]} * ");
            }

            Console.WriteLine($"{digits[digitLen - 1]} = {result}");

        }
    }
}
