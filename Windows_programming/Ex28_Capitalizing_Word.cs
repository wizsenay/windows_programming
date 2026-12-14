using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex28_Capitalizing_Word
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies28 - CAPITALIZING WORD]------------------               
                Write a program that accept arbitrary string input from the user and converts the first letter of every word to uppercase. 
                
                Test Data :
                    Input the string : hello my friends!
                
                Expected Output :
                    Input with first letter uppercase: Hello My Friends!
                                
                """);
        }

        public static void capitalizingWord()
        {
            Console.Write("Input the String: ");
            string input = Console.ReadLine();

            string output="";
            output += char.ToUpper(input[0]);            

            for (int i = 1; i < input.Length; i++)
            {
                if (input[i - 1] == ' ')
                    output += char.ToUpper(input[i]);
                else
                    output += input[i];
            }

            Console.WriteLine($"Input with first letter uppercase: {output}");
        }
    }
}
