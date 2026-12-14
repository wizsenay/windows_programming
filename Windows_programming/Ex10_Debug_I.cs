using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex10_Debug_I
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies10 - DEBUG I]------------------
                1. What is the problem with the code below?
                
                    int num = int.Parse(Console.ReadLine());
                    int start = 0;
                    while (start != num)
                    {   
                        start += 2;
                        Console.WriteLine(start);
                    }
                
                2. How to fix?
                
                """);
        }

        public static void PrintTheAnswer()
        {
            Console.WriteLine("""
                
               Answer for EX-9:
                    1. The problem in the code is that, it will lead the program to be infinity loop
                        when we pass a negative number the condittion will be true for infinity time so we have to be sure the condition is to be < form 0

                    2. the debuged code:
               
                    int num = int.Parse(Console.ReadLine());
                    int start = 0;
                    while (start != num && num >= 0) //make sure num is not negative to privent infinity loop
                    {   
                       start += 2;
                       Console.WriteLine(start);
                    }
               """);

        }
    }
}
