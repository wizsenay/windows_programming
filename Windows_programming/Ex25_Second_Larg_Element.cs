using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex25_Second_Larg_Element
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies25 - SECOND LARGEST ELEMENT]------------------               
                Write a program to find second largest element in an given array of integers 
                
                Sample Output: 
                    secondLargestElement([12,3,5,10 ])  10                                
                                
                """);
        }

        public static void printSecondMax()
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

            //-----[find second maximum number]------
            int max = numbers[0];
            int secoundMax = 0;

            for (int i = 1; i < len; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }                
            }

            for (int i = 0; i < len; i++)
            {
                if (numbers[i] > secoundMax && numbers[i] < max)
                    secoundMax = numbers[i];
            }

            Console.WriteLine($"""
                Output:
                    The Secound Maximum Number is : {secoundMax}                    
                """);
        }
    }
}
