using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex24_Array_Even_Odd
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies24 - ARRAY EVEN ODD]------------------               
                Write a program to find the number of even and odd integers in a given array of integers                
                                
                """);
        }

        public static void printEvenOdd()
        {
            Console.Write("How may Elements would you like to enter: ");
            int len = int.Parse(Console.ReadLine());

            int[] numbers = new int[len];

            Console.WriteLine("Please enter each elements: ");
            for (int i = 0; i < len; i++)
            {
                Console.Write($"Enter Element {i + 1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            //-----[find number of even and odd numbers]------
            int numOfEven = 0;
            int numOfOdd = 0;

            for (int i = 0; i < len; i++)
            {
                if (numbers[i] % 2 == 0)                
                    numOfEven++;                
                else
                    numOfOdd++;
            }

            Console.WriteLine($"""
                Output:
                    There is/are {numOfEven} Even number/s.
                    And there is/are {numOfOdd} Odd number/s.
                """);
        }
    }
}
