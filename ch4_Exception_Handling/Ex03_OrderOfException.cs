using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex03_OrderOfException
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies 3]------------------
                ORDER OF EXCEPTION

                   (A)                                 ||   (B)
                                                       || 
                void function1() {                     || void function() {
                   try                                 ||     try {
                   {                                   ||       //code
                      // code                          ||     } 
                   }                                   ||     catch (Exception1 ex)
                   catch(Exception ex)                 ||     {
                   {                                   ||        ...
                       ...                             ||     }
                   }                                   ||     catch (Exception ex)
                   catch(Exception1 ex)                ||     {
                   {   ... }                           ||        ...
                }                                      ||     }
                                                       ||     //if no rethrow occurs
                                                       ||     //execution resumes here
                                                       || }
                """);
        }
        public static void PrintTheAnswer()
        {
            Console.WriteLine("""

                Answer for EX-3:
                    -> B is the correct one 
                        - when we see the catch block on the both (A) and (B) code snipts we can observe that what we checks first,
                        - In (B) first we try to check a specific exception 'Exception1 ex' then over all if there is any other exception. This one is the correct way.
             """);

        }
    }
}
