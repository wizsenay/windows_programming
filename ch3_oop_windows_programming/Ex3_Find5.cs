using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Program3
    {
        int number1;
        int number2;

        public Program3(int num1, int num2)
        {
            this.number1 = num1;
            this.number2 = num2;

        }

        public bool checkif5()
        {
            if (number1 == 5 || number2 == 5 ||
                (number1+number2) == 5 || (number1 - number2) == 5)
                return true;
            
            return false;
        }
    }

    class TestProgram3
    {
        public static void testProgram3()
        {
            Console.Write("Enter the first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int num2 = int.Parse(Console.ReadLine());

            
            Program3 p = new Program3(num1, num2);
            bool value = p.checkif5();

            Console.WriteLine($"{value}");

        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies3: Find5]-------------------
                Write a C# program that accept two integers and return true if either one is 5 or their sum or difference is 5. 
                    Class names: Program3, TestProgram3(Main method)
                    Attributes: number1 and number2
                    Method: checkIf5
                
                    Sample Output: 
                        Enter the first number: 5
                        Enter the second number: 3
                        True 

                        Enter the first number: 3
                        Enter the second number: 4
                        False
                
                -------------------------------------------------------------

                """);
        }
    }
}
