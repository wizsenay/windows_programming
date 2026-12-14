using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class DigitToWord
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies4]------------------
                Write a program that asks for a digit (0-9), and depending on the input, shows the digit as a word (in English). Use a switch statement.
                
                Example
                    0 --- Zero
                    1 --- One
                    ….
                    9 --- Nine
                

                """);
        }
        public static void ToWord()
        {
            Console.Write("Enter Any digit from 0 to 9: ");
            int userInput = int.Parse(Console.ReadLine());

            if (userInput >= 0 && userInput <= 9)
            {
                Console.Write($"The eqivalent word for {userInput} is: ");
                switch (userInput)
                {
                    case 0:
                        Console.WriteLine("Zero");
                        break;
                    case 1:
                        Console.WriteLine("One");
                        break;
                    case 2:
                        Console.WriteLine("Two");
                        break;
                    case 3:
                        Console.WriteLine("Three");
                        break;
                    case 4:
                        Console.WriteLine("Four");
                        break;
                    case 5:
                        Console.WriteLine("Five");
                        break;
                    case 6:
                        Console.WriteLine("Six");
                        break;
                    case 7:
                        Console.WriteLine("Seven");
                        break;
                    case 8:
                        Console.WriteLine("Eight");
                        break;
                    case 9:
                        Console.WriteLine("Nine");
                        break;                    
                }                
            }
            else
                Console.WriteLine("Out of range, please try again later");
        }
    }
}
