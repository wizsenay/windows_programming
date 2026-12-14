using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Ex12_Matrix
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies12 - MATRIX]------------------
                Write a program that reads from the console a positive integer number N (N < 20) and prints a matrix of numbers as on the figures below:                                
                        N = 3
                    ___________
                   | 1 | 2 | 3 |
                   |---|---|---|
                   | 2 | 3 | 4 |
                   |---|---|---|
                   | 3 | 4 | 5 |
                   |---|---|---|
                """);
        }

        public static void matrix()
        {
            Console.Write("Enter the number of row/colomn(it have to be <20 and >0): ");
            int num = int.Parse(Console.ReadLine());

            if(num > 19 || num <= 0)
            {

                Console.WriteLine("incorect input! pls try agin");
                return;
            }

            for (int i = 1; i <= num; i++)
            {
                int printNum = i;
                for (int j= 0; j < num; j++)
                {
                    Console.Write($"{printNum}  ");
                    printNum++;

                }
                Console.WriteLine();
            }            
                

        }
    }
}
