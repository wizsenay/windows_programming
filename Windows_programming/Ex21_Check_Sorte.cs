using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex21_Check_Sorte
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies21 - IF SORTED ASCENDING]------------------               
                               
                If sorted ascending
                    Given an array of three integers, write a method that checks if they are sorted in ascending order.
                
                Expected input and output
                    IfSortedAscending([3, 7, 10])→ true 
                    IfSortedAscending([74, 62, 99])→ false
                
                """);
        }

        public static bool ifSortedAscending(int[] numbers)
        {
            
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > numbers[i + 1])
                    return false;
            }

            return true;
        }

        public static void display()
        {
            int[] numbers = new int[3];

            Console.Write("\nEnter the first element: ");
            numbers[0] = int.Parse(Console.ReadLine());

            Console.Write("\nEnter the second element: ");
            numbers[1] = int.Parse(Console.ReadLine());

            Console.Write("\nEnter the third element: ");
            numbers[2] = int.Parse(Console.ReadLine());


            bool result = ifSortedAscending(numbers);
            string isAscending = result ? "assending order" : "not assending order";
            Console.WriteLine($"""
                ----------[  ]-----------
                Your array is looks like [{numbers[0]},{numbers[1]},{numbers[2]}]
                And it is {isAscending}
                """);
        }
    }
}
