using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex16_Num_Contain_3
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies16 - NUMBER CONTAINS 3]------------------               
                
                If number contains 3
                    Write a method that checks if given number (positive integer) contains digit 3. Do not convert number to other type. Do not use built-in functions like Contains(), StartsWith(), etc.
                
                Expected input and output
                    IfNumberContains3(7201432) → true IfNumberContains3(87501) -> false
                
                """);
        }

        public static bool ifNumberContains3(int num)
        {
            int len = num.ToString().Length;

            int rem;
            
            for (int i = 1; i <= len; i++)
            {
                rem = num % 10;
                num = num / 10;
                
                if(rem == 3)
                {
                    return true;
                }
            }
            return false;
        }

        public static void display()
        {
            Console.Write("Enter any Number: ");
            int num = int.Parse(Console.ReadLine());

            Console.WriteLine($"{ifNumberContains3(num)}");
        }

    }
}
