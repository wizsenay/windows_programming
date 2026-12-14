using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Program8
    {
        int num1;
        int num2;

        public Program8(int num1, int num2)
        {
            this.num1 = num1;
            this.num2 = num2;
        }

        public int checkNearest()
        {
            int defNum1 = Math.Abs(100 - num1);
            int defNum2 = Math.Abs(100 - num2);

            if (defNum1 == defNum2)
                return 0;
               
            int nearest = defNum1 < defNum2 ? num1 : num2;            

            return nearest;
        }
    }

    class TestProgram8
    {
        public static void testProgram8()
        {
            Console.Write("Enter the first number: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the second number: ");
            int num2 = int.Parse(Console.ReadLine());



            Program8 near = new Program8(num1, num2);            

            Console.WriteLine($"{near.checkNearest()}");


        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies8: Near To 100]-------------------
                Write a C# program to check which number nearest to the value 100 among two given integers. Return 0 if the two numbers are equal.    
                    Class names: Program8 , TestProgram8(Main method)
                    Attributes: number1, number2
                    Method: checkNearest
                
                    Sample Output: 
                        Enter the first number: 89
                        Enter the second number: 92
                        92
                
                -------------------------------------------------------------

                """);
        }
    }
}
