using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex22_Frequency_Of_Element
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies22 - FREQUENCY OF ELEMENT]------------------               
                Write a method in C# to count the frequency of each element of an array. 
                
                Test Data :
                 Input elements in the array :
                    22 26 14 22 14 22
                
                Expected Output :
                    22 occurs 3 times
                    26 occurs 1 times
                    14 occurs 2 times
                                
                """);
        }

        public static void printFrequency()
        {
            Console.Write("How may Elements would you like to enter: ");
            int len = int.Parse(Console.ReadLine());

            int[] numbers = new int[len];

            Console.WriteLine("Please enter each elements: ");
            for (int i = 0; i < len; i++)
            {
                Console.Write($"Enter Element {i+1}: ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            //-----[find repeted number]------

            int[,] freq = new int[len,2];
            int currentFreqLength = 0;
            bool isSameNumberThere;

            for (int i = 0; i < len; i++)
            {
                isSameNumberThere = false;
                for (int j = 0; j < currentFreqLength; j++)
                {
                    if (numbers[i] == freq[j,0])
                    {
                        freq[j, 1]++; //= freq[j,1] + 1;
                        isSameNumberThere = true;
                    }
                }
                if (!isSameNumberThere)
                {                    
                    freq[currentFreqLength, 0] = numbers[i];
                    freq[currentFreqLength, 1] = 1;
                    currentFreqLength++;
                }
            }
            Console.WriteLine("\nOutput: ");
            for (int i = 0; i < currentFreqLength; i++)
            {
                Console.WriteLine($"\t{freq[i, 0]} occurs {freq[i, 1]} times.");
            }
            
            
        }
        
    }
}
