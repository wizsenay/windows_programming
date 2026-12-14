using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex29_Palindrome
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies29 - PALINDROME]------------------               
                Write a C# program that checks whether a passed string is palindrome or not?
                
                A palindrome is word, phrase, or sequence that reads the same backward as forward, e.g., madam or nurses run.
                                
                """);
        }

        public static void palindrome()
        {
            Console.Write("Input the String: ");
            string input = Console.ReadLine();
            
            string reverse = "";

            for (int i = input.Length - 1; i >= 0; i--)
            {
                reverse += input[i];
            }

            if (reverse.Equals(input))
            {
                Console.WriteLine($"{input} is a palindrome word.");
            } 
            else
            {
                Console.WriteLine($"{input} is not a palindrome word.");
            }
        }
    }
}
