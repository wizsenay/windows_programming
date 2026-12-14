using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Dangling_Else_Problem
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies6: Dangling Else Problem]------------------
                1. What is the output of the following code? When x=4;
                   _______________________________________________________________________
                  |C# - code                                                              |
                  |-----------------------------------------------------------------------|
                  |  int num=5;                                                           |
                  |  if(num<10)                                                           |
                  |		Console.WriteLine(“Number is less than 10”);                      |
                  |  else                                                                 |
                  |		if(num<5)                                                         |
                  |			Console.WriteLine(“Number is less than 5”);                   |
                  |		else                                                              |
                  |			Console.WriteLine(“Number is equal to or greater than 5”);    |
                  |_______________________________________________________________________|

                2. How do we fix it?
                
                """);
        }
        public static void PrintTheAnswer()
        {
            Console.WriteLine("""

                Answer for EX-6:
                    1.The output will be:
                            -> Number is less than 10
                    2.How do we fix it?
                        -> by rearrange the if esle statement, the easy way is we can remove the outer else statment.
                   _______________________________________________________________________
                  |C# - code - the corrected one                                          |
                  |-----------------------------------------------------------------------|
                  |  int num=5;                                                           |
                  |  if(num<10)                                                           |
                  |		Console.WriteLine(“Number is less than 10”);                      |
                  |		if(num<5)                                                         |
                  |			Console.WriteLine(“Number is less than 5”);                   |
                  |		else                                                              |
                  |			Console.WriteLine(“Number is equal to or greater than 5”);    |
                  |_______________________________________________________________________|
                
                """);

        }
    }
}
