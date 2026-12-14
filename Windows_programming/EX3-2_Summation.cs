using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Windows_programming
{
    internal class Summation
    {
        int num1;
        int num2;
        int result;

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies3.2]------------------
                Design a full class that accepts two number from user and find the sum of the numbers and display it.
                
                """);
        }

        public void add()
        {
            this.userInput();
            this.result = num1 + num2;            
        }

        private void userInput() 
        {
            Console.Write("\nEnter the 1st number: ");
            this.num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the 2nd number: ");
            this.num2 = int.Parse(Console.ReadLine());

        }

        public void display()
        {
            Console.WriteLine($"""
                --------[result]--------
                The summation of {this.num1} and {this.num2} is: 
                    {this.num1} + {this.num2} = {this.result}
                """);
        }
    }
}
