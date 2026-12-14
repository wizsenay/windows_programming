using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class EX9_Bad_Loop
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies9 - BAD LOOP]------------------
                Write the output of the following loop statements 
                
                1. for (int i = 10; i < 5; i=i+1) 
                 {
                    Console.WriteLine("How many times do I print?");
                 }
                
                2. for (int i = 10; i >= 1; i=i+1) 
                {
                	  Console.WriteLine("How many times do I print?");
                }
                
                3. int i = 1;
                 while (i < 20) 
                 {
                	   Console.WriteLine("How many times do I print?");
                 }
                
                

                """);
        }

        public static void PrintTheAnswer()
        {
            Console.WriteLine("""

               Answer for EX-9:
                   -> 1. The output will be: 0 times.
                   -> 2. The output will be: Infinite times.
                   -> 3. The output will be: Infinite times.
               """);

        }    
    }
}
