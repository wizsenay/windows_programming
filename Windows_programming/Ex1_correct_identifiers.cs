using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class CorrectIdentifiers
    {
        public void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies1]------------------
                    Identify the correct identifiers
                        1. int Class=2;
                        2. int 2pac = 6;
                        3. int _2pac;
                        3. string greeting = \"Hello\";
                        4. int numberOfClients= 100;
                        5. int new;
                """);
        }
        public void PrintTheAnswer()
        {
            Console.WriteLine("""

                Answer for EX-1:
                    -> '_2pac, greeting and numberOfClinets' are the correct identifyers.
                        -----  --------     ---------------              
                """);            
                
        }
    }
}
