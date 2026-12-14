using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    class Ex02_ExceptionType
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies2]------------------
                1. What exception types can be caught by the following handler?
                        
                        catch (Exception e) {
                            ...
                        } 
                2. What is wring with using this type of exception handler?
                """);
        }
        public static void PrintTheAnswer()
        {
            Console.WriteLine("""

                Answer for EX-2:
                    ->1. it catchs every type of exception
                    ->2. This exception catches a broad range of exceptions. Sometimes it is better to catch a specific exception.
                """);

        }
    }
}
