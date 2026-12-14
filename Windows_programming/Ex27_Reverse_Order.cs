using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex27_Reverse_Order
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies27 - REVERSE ORDER]------------------               
                Write a program in C# Sharp to print individual characters of the string in reverse order. 
                
                Test Data :
                    Input the string : H i L C o E
                
                Expected Output :
                    The characters of the string in reverse are : E o C L i H
                                
                """);
        }

        public static void reverseOrder()
        {
            Console.Write("Input the String: ");
            string input = Console.ReadLine();

            string reverse = "";

            for (int i = input.Length - 1; i >= 0; i--)
            {
                reverse += input[i];
            }

            Console.WriteLine($"The characters of the string in reverse are : {reverse}");
        }
    }
}
