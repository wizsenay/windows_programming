using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Expresion
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies3.1]------------------
                    A. What are the values of the following expressions?
                        1) 10/3
                        2) 5.2/2.0
                        3) 9 % 3
                    B. What is the order of the following expression?
                        1)X = 2 * 5 / 3+ 3 * 5 + 7
                
                """);
        }
        public static void PrintTheAnswer()
        {
            Console.WriteLine($"""

                Answer:
                    for EX-3.1,A:                    
                        1) 10 / 3 = {10/3}
                        2) 5.2 / 2.0 = {5.2 / 2.0}
                        3) 9 % 3 = {9 % 3}

                    for EX-3.1,B:
                        the order of this(X = 2 * 5 / 3 + 3 * 5 + 7 expresion is ((((2*5)/3)+(3*5))+7)
                            -> 1st - 2 * 5 = l
                            -> 2nd - l / 3 = k
                            -> 3rd - 3 * 5 = m
                            -> 4th - k + m = n
                            -> 5th - n + 7 = final result

                        And the output will be: {2 * 5 / 3 + 3 * 5 + 7}
                """);

        }
    }
}
