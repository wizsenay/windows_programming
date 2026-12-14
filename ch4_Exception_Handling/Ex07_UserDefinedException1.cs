using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex07_UserDefinedException1
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""
                
                -----------------[Exercies 7: User defined exception]------------------
                Write a program that takes a positive integer from the console and prints the square root of this integer. If the input is negative or invalid print "Invalid Number" in the console. In all cases print "Good Bye".
                
                """);
        }        

        static double square(double num)
        {
            if (num < 0)
                throw new NegativeNumberException();
            return (Math.Pow(num, 2));
        }

        public static void HandleTheException()
        {
            try
            {
                Console.Write("Enter A positive integer: ");
                double num = double.Parse(Console.ReadLine());                
                Console.WriteLine($"{square(num)}");
            }
            catch (NegativeNumberException e)
            {
                Console.WriteLine($"""
                    There is an Exeception: {e.Message}
                    Invalid Number
                    """);
            }
            catch (FormatException e)
            {
                Console.WriteLine($"""                    
                    There is an Exeception: {e.Message}
                    Invalid Number
                    """);
            }
            finally
            {
                Console.WriteLine("Good Bye");
            }
            
        }
    }

    class NegativeNumberException : ApplicationException
    {
        private string message;

        public string Message {
            get { return message; }
            set { message = value; }
        }
        public NegativeNumberException()
        {
            message = "You Enter Negative Number";
        }
        public NegativeNumberException(string message)
        {
            this.message = message;
        }
    }
}
