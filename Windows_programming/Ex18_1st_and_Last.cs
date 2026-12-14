using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex18_1st_and_Last
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies18 - FIRST AND LAST DIGIT]------------------               
                                
                Write a program to find the first and last digit of the number? 
                
                Sample Output: 
                    Enter the number: 12345
                    The first digit is: 1 
                    The last digit is: 5

                
                """);
        }

        public static void printFirstLastDigit()
        {
            Console.Write("Enter the number: ");
            int num = int.Parse(Console.ReadLine());

            int len = num.ToString().Length;
            int firstNum, lastNum;
            
            firstNum = num / (int)(Math.Pow(10, len-1));
            lastNum = num % 10;

            Console.WriteLine($"""
                
                The first digit is: {firstNum} 
                The last digit is: {lastNum}
                """);
        }

    }
}
