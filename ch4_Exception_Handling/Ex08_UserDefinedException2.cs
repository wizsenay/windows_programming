using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex08_UserDefinedException2
    {
        public static void PrintTheExercies()
        {
            Console.WriteLine("""
                
                -----------------[Exercies 8: User defined exception]------------------
                Write a method ReadNumber(int start, int end) that reads an integer from the console in the range [start…end]. 
                
                In case the input integer is not valid or it is not in the required range throw appropriate exception. 
                
                Using this method, write a program that takes 10 integers a1, a2, …, a10 such that 1 < a1 < … < a10 < 100.
                
                (When invalid number is used we can throw Exception because there is no other exception that can better describe the problem. As an alternative we can define our own exception class called in a way that better describes the problem, e.g. InvalidNumberException)
                
                """);
        }

        static void ReadNumber(int start, int end)
        {
            int[] numbers = new int[10];

            if (start < 0)
                throw new InvalidNumberException();
            if (start + 9 > end)
                throw new InvalidStartingNumberException("At list 10 difference between End and Start");

            for (int i = 0; i <= 9; i++)
            {                 
                bool goToNextIteration = true;
                do
                {
                    Console.Write($"Enter element {i + 1}: ");
                    int input = int.Parse(Console.ReadLine());
                    if (input <= start || input >= end)
                        throw new InvalidNumberException();

                    if (i > 0)
                    {
                        if (numbers[i - 1] < input)
                        {
                            numbers[i] = input;
                            goToNextIteration = true;
                        }
                        else
                        {
                            Console.WriteLine($"element {i} have to be greter than element {i-1}({numbers[i - 1]})");
                            goToNextIteration = false;
                        }
                    }

                } while (!goToNextIteration);
            }
            
        }

        public static void tryReadNumver()
        {
            try
            {
                Console.Write("Enter The Start Number: ");
                int start = int.Parse(Console.ReadLine());

                Console.Write("Enter The Last Number: ");
                int end = int.Parse(Console.ReadLine());

                ReadNumber(start, end);

            }
            catch (InvalidNumberException e)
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
            catch (InvalidStartingNumberException e)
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

    class InvalidNumberException: ApplicationException
    {
        private string message = "Out of given range";
        public InvalidNumberException()
        {
        }        

        public override string Message => message;        
    }

    class InvalidStartingNumberException : ApplicationException
    {
        private string message = "Strat form 0";
        public InvalidStartingNumberException()
        {
        }

        public InvalidStartingNumberException(string message)
        {
            this.message = message;
        }

        public override string Message => message;
    }
}
