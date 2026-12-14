using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex26_Count_Word
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies26 - COUNT WORD]------------------               
                Write a program in C# Sharp to count the total number of words in a string.
                
                Test Data :
                	Input the string : This is the second exercise
                
                Expected Output :
                	Total number of words in the string is : 5
                
                Note
                    Check whether the current character is white space or new line or tab character
                                
                """);
        }

        public static void countWord()
        {
            Console.Write("Input the String: ");
            string input = Console.ReadLine();
            int count = 1;

            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] == ' ' || input[i] == '\t'  || input[i] == '\n')                
                    count++;              
            }

            Console.WriteLine($"Total number of words in the string is: {count}");
        }
    }
}
