using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex23_max_min
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies23 - MAXIMUM AND MINIMUM ELEMENT]------------------               
                Write a program in C# Sharp to find maximum and minimum element in an array.
                
                Test Data :
                    Input elements in the array : 
                        12 56 8 97 14 10
                
                Expected Output :
                    Maximum element is : 97
                    Minimum element is : 8
                
                                
                """);
        }

        public static void printMaxMin()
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

            //-----[find maximum and minimum number]------
            int max = numbers[0];
            int min = numbers[0]; 

            for (int i = 1; i < len; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }

                if (numbers[i] < min)
                {
                    min = numbers[i];
                }
            }

            Console.WriteLine($"""
                Output:
                    Maximum Element is : {max}
                    Minimum Element is : {min}
                """);            
        }
    }
}
