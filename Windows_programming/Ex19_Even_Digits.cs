using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex19_Even_Digits
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies19 - NUMBER OF EVEN DIGITS]------------------               
                
                Number of Even Digits
                    Write a method that return the number of even digits in the given number (positive integer). Do not convert number to other type. Do not use built-in functions like Contains(), StartsWith(), etc.
                
                Expected input and output
                    NumberOfEvenDigits(7201432) → 4
                    NumberOfEvenDigits(97511) → 0
                
                """);
        }

        public static int numberOfEvenDigits(int num)
        {
            int len = num.ToString().Length;

            int rem, count=0;

            for (int i = 1; i <= len; i++)
            {
                rem = num % 10;
                num = num / 10;

                if (rem % 2 == 0)
                {
                    count++;
                }
            }
            return count;
        }

        public static void display()
        {
            Console.Write("Enter any Number: ");
            int num = int.Parse(Console.ReadLine());

            Console.WriteLine($"There are {numberOfEvenDigits(num)} even numbers in {num}");
        }
    }
}
