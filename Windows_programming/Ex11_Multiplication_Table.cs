using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex11_Multiplication_Table
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies11 - Multiplication Table]------------------
                On ith line print, i*1, i*2, i*3, ... , i*i
                Total number of lines is an input. Display lines starting with 1.
                
                  Please enter the number of lines in the multiplication table: 9
                    1
                    2   4
                    3   6   9
                    4   8  12  16
                    5  10  15  20  25
                    6  12  18  24  30  36
                    7  14  21  28  35  42  49
                    8  16  24  32  40  48  56  64
                    9  18  27  36  45  54  63  72  81
                
                
                """);
        }

        public static void multiplicationTable()
        {
            Console.Write("Please enter the number of lines in the multiplication table: ");
            int lineNum = int.Parse(Console.ReadLine());

            for (int i = 1; i <= lineNum; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write($"{i * j}  ");
                }
                Console.WriteLine();
            }            
        }
    }
    
}
