using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
   class Ex01_checkCode
   {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies1]------------------
                Is the following code legal?
                        
                        try {
                            ...
                        } finally {
                            ...
                        }
                """);
        }
        public static void PrintTheAnswer()
        {
            Console.WriteLine("""

                Answer for EX-1:
                    -> yes it is legal.              
                """);

        }
    }
}
