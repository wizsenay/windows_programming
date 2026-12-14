using ch4_Exception_Handling;
using System;

namespace ch4
{
    class HelloEthiopia
    {
        static void Main(String[] args)
        {
            int i;
            do
            {
                Console.Write(""" 


                *****************************************************
                ==============[ C# CHAPTER 4 EXERSICES ]=============
                *****************************************************
                
                Which exercise would you like to See?
                    1. Ex-1   - Is This Code Legal?
                    2. Ex-2   - What Exception Type?
                    3. Ex-3   - Order of Exception
                    4. Ex-4   - IndexOutOfRangeException
                    5. Ex-5   - OverflowException
                    6. Ex-6   - FormatException
                    7. Ex-7   - User Defined Exception1
                    8. Ex-8   - User Defined Exception2
                    9. EX-9   - Other Exercise - File not found exception
                    10.Ex-10  - Other Exercise - Null reference exception
                    11.Ex-11  - Other Exercise - Key not found excepyion
                    12.Ex-12  - Other Exercise - Argument Exception
                    13.Ex-13  - Other Exercise - IOException

                TO EXIT FROM THE PROGRAM ENTER 0
                
                please enter your preference: 
                """);
                i = int.Parse(Console.ReadLine());

                switch (i)
                {
                    case 1:
                        Ex01_checkCode.PrintTheExercies();
                        Ex01_checkCode.PrintTheAnswer();
                        break;
                    case 2:
                        Ex02_ExceptionType.PrintTheExercies();
                        Ex02_ExceptionType.PrintTheAnswer();
                        break;
                    case 3:
                        Ex03_OrderOfException.PrintTheExercies();
                        Ex03_OrderOfException.PrintTheAnswer();
                        break;
                    case 4:
                        Ex04_AddingException.PrintTheExercies();
                        Ex04_AddingException.addException();
                        break;
                    case 5:
                        Ex05_AddingException2.PrintTheExercies();
                        Ex05_AddingException2.addException();
                        break;
                    case 6:
                        Ex06_FormatException.PrintTheExercies();
                        Ex06_FormatException.HandlleFormatExceptions();
                        break;
                    case 7:
                        Ex07_UserDefinedException1.PrintTheExercies();
                        Ex07_UserDefinedException1.HandleTheException();
                        break;
                    case 8:
                        Ex08_UserDefinedException2.PrintTheExercies();
                        Ex08_UserDefinedException2.tryReadNumver();
                        break;
                    case 9:
                        EX09_Slef_FileNotFound.fillNotFoundEx();
                        break;
                    case 10:
                        Ex10_self_nullReferenceEx.nullReferenceEx();
                        break;
                    case 11:
                        Ex11_self_keyNotFounEx.keynotfoundex();
                        break;
                    case 12:
                        Ex12_self_argumentEX.argumentEx();
                        break;
                    case 13:
                        Ex13_self_ioEx.ioEx();
                        break;
                    default:
                        Console.WriteLine("Incorect input! please try again");
                        break;
                }


            } while (i != 0);

        }
    }
}
