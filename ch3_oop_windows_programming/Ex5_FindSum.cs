using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Program5
    {
        int number1;
        int number2;
        int number3;

        public Program5(int number1, int number2, int number3)
        {
            this.number1 = number1;
            this.number2 = number2;
            this.number3 = number3;
        }

        public bool chechkIfPossible()
        {
            int bigNum = findBigNum();

            if (bigNum == 1 && number1 == (number2 + number3))
                return true;
            else if (bigNum == 2 && number2 == (number1 + number3))
                return true;
            else if (bigNum == 3 && number3 == (number1 + number1))
                return true;

            return false;
        }

        private int findBigNum()
        {
            if (number1 >= number2 && number1 >= number3)
                return 1;
            else if (number2 >= number1 && number2 >= number3)
                return 2;
            else if (number3 >= number1 && number3 >= number2)
                return 3;
            return -1;
        }
    }

    class TestProgram5
    {
        public static void testProgram5()
        {
            Console.Write("Enter the first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("Enter the third number: ");
            int num3 = int.Parse(Console.ReadLine());


            Program5 p = new Program5(num1, num2, num3);
            bool value = p.chechkIfPossible();

            Console.WriteLine($"{value}");

        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies5: Check If Possible]-------------------
                Write a C# program to check if it is possible to add two integers to get the third integer from three given integers
                    Class names: Program5,  TestProgram5(Main method)
                    Attributes: number1 , number2 and number3
                    Method: checkIfPossible
                
                    Sample Output: 
                        Enter the first number: 5
                        Enter the second number: 3
                        Enter the third number: 2
                        True 

                        Enter the first number: 3
                        Enter the second number: 4
                        Enter the third number: 5
                        False
                -------------------------------------------------------------

                """);
        }
    }
}
