using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Program6
    {
        int number1;
        int number2;
        int number3;

        public Program6(int num1, int num2, int num3)
        {
            this.number1 = num1;
            this.number2 = num2;
            this.number3 = num3;
        }

        public bool checkRightmostDigit()
        {
            if ((number1 % 10) == (number2 % 10) || (number1 % 10) == (number3 % 10) ||
                (number2 % 10) == (number3 % 10))
                return true;

            return false;
        }
    }

    class TestProgram6
    {
        public static void testProgram6()
        {
            Console.Write("Enter the first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("Enter the third number: ");
            int num3 = int.Parse(Console.ReadLine());


            Program6 p = new Program6(num1, num2, num3);
            bool value = p.checkRightmostDigit();

            Console.WriteLine($"{value}");

        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies6: Same Rightmost Digit]-------------------
                Write a C# program to check if two or more non-negative given integers have the same rightmost digit. 
                    Class names: Program6 , TestProgram6(Main method)
                    Attributes: number1 , number2 and number3
                    Method: checkRigtmostDigit
                
                    Sample Output: 
                        Enter the first number: 50
                        Enter the second number: 30
                        Enter the third number: 20
                        True 

                        Enter the first number: 31
                        Enter the second number: 43
                        Enter the third number: 52
                        False
                
                -------------------------------------------------------------

                """);
        }
    }
}
