using System;
using System.Diagnostics;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;


//The using keyword: is used for including the namespaces in the program
using Windows_programming;

namespace HelloEthiopiaApplication
{
    // namespace declaration: is a collection of classes. 
    class HelloEthiopia 
    {
        //The class keyword: is used for declaring a class.

        //defines the Main method: which is the entry point for all C# programs. 
        static void Main(String[] args)
        {
            // -> /*...*/ and // :- are ignored by the compiler and them are used to add comments in the program
            /*my first program in c#*/
            Console.WriteLine("Hello Ethiopia");
            //Console.ReadKey(); we don't need you anymore

            /* 
             *   ========================= 
             *      c# - basic syntax
             *      trying Eg1_rectangle_b-syntax.cs
             */
            // instatiaing a rectangle class 
            int i;
            do
            {
                Console.Write("""


                *****************************************************
                =================[ C# EXERSICES ]====================
                *****************************************************
                hot reload
                Which exercise would you like to See?
                    1.  Ex-1   - correct identifiers
                    2.  Ex-2   - appropriate Variable
                    3.  Ex-3.1 - opereation and expression
                    4.  Ex-3.2 - summation
                    5.  EX-4   - Number Grade to Letter Grade
                    6.  EX-5   - Number(0-9) to Word(Zero-Nine)
                    7.  EX-6   - Dangling Else Problem
                    8.  EX-7   - Sum and Print Star
                    9.  EX-8   - Sum 1 - 10 and Print Star
                    10. EX-9   - Bad Loop
                    11. EX-10  - Debug
                    12. EX-11  - Multiplication Table
                    13. EX-12  - Numbers Matrix
                    14. EX-13  - Divisible by 2 or 3
                    15. EX-14  - Is Leap Year
                    16. EX-15  - Even Number(1 - 99)
                    17. EX-16  - If number contains 3
                    18. EX-17  - Digits Sum
                    19. EX-18  - Fist Last Digit
                    20. EX-19  - Number of Even Digits
                    21. EX-20  - Digits Product
                    22. EX-21  - If Sorted Ascending
                    23. EX-22  - Frequency of each Element
                    24. EX-23  - Maximum Mimimun Element
                    25. EX-24  - Even Odd in Array
                    26. EX-25  - Secound Largest Element
                    27. EX-26  - Count Words
                    28. EX-27  - Reverse Order
                    29. EX-28  - Capitalizing Words
                    30. EX-29  - Palindrome

                TO EXIT FROM THE PROGRAM ENTER 0
                
                please enter your preference: 
                """);
                i = int.Parse(Console.ReadLine());

                switch (i)
                {
                    /*case 0:
                        Rectangle rect = new Rectangle();

                        rect.Acceptdetails();
                        rect.Display();
                        break;*/
                    case 1:
                        CorrectIdentifiers cr = new CorrectIdentifiers();
                        cr.PrintTheExercies();
                        cr.PrintTheAnswer();
                        break;
                    case 2:

                        AppropriateVariable.PrintTheExercies();
                        AppropriateVariable[] employees = new AppropriateVariable[100];
                        int empNum = 0;

                        string FirstName;
                        string LastName;
                        int age;
                        char gender = '\0';

                        bool isUserWantToBack;
                        do
                        {
                            
                            Console.Write($"""

                                ------------------------------------------------
                                -----------[Create an employee object]----------

                                currently there are/is {empNum} employees, you can add upto {100-empNum} employees

                                what do you want to do?
                                1. Add a new Employee
                                2. List all Employee                                
                                3. BACK
                                
                                Enter your choice: 
                                """);

                            int userInput = int.Parse(Console.ReadLine());

                            if (userInput == 1)
                            {
                                isUserWantToBack = false;

                                long id = unicId(employees, empNum);

                                Console.WriteLine("\nEnter The Appropriate information of the Emplloye");
                                Console.Write("First Name: ");
                                FirstName = Console.ReadLine();

                                Console.Write("Last Name: ");
                                LastName = Console.ReadLine();

                                Console.Write("Age: ");
                                age = int.Parse(Console.ReadLine());


                                bool isGenderCorect;
                                Console.Write("""
                            Select Gender: 
                                M For male;
                                F for female;
                                
                            enter your cohice: 
                            """);                                
                                do
                                {
                                    string g = Console.ReadLine();
                                    if (g == "M" || g == "F" || g == "m" || g == "f")
                                    {
                                        if (g == "M" || g == "m")
                                            gender = 'M';
                                        else
                                            gender = 'F';
                                        isGenderCorect = true;
                                    }
                                    else
                                    {
                                        Console.WriteLine("Incorect input pls select either 'M' for male or 'F' for female");
                                        isGenderCorect = false;
                                    }
                                } while (!isGenderCorect);


                                AppropriateVariable newEmploye = new AppropriateVariable(id, FirstName, LastName, age, gender);
                                employees[empNum] = newEmploye;
                                empNum = empNum + 1;
                                
                            }
                            else if (userInput == 2)
                            {
                                Console.WriteLine("Employess: [");
                                for (int j = 0; j < empNum; j++)
                                {
                                    Console.WriteLine($$"""
                                            employee {{j+1}}: { 
                                                id       : {{employees[j].id}}
                                                Full Name: {{employees[j].Fristname}} {{employees[j].LastName}}
                                                Age      : {{employees[j].age}}
                                                gender   : {{employees[j].gender}}
                                            }

                                        """);
                                }
                                if (empNum == 0)
                                    Console.WriteLine("\t0 employee");
                                Console.WriteLine("]");
                                isUserWantToBack = false;
                            }
                            else if (userInput == 3)
                            {
                                isUserWantToBack = true;
                            }
                            else
                            {
                                isUserWantToBack = false;
                                Console.WriteLine("Incorect Input! please try again");
                            }
                        } while (!isUserWantToBack);
                        break;
                    case 3:
                        {
                            Expresion.PrintTheExercies();
                            Expresion.PrintTheAnswer();

                            break;
                        }
                    case 4:
                        {
                            Summation.PrintTheExercies();
                            Summation s = new Summation();
                            s.add();
                            s.display();
                            break;
                        }
                    case 5:
                        {
                            Grade_calc.PrintTheExercies();
                            Grade_calc g = new Grade_calc();
                            g.userInput();
                            g.display();
                            break;
                        }
                    case 6:
                        {
                            DigitToWord.PrintTheExercies();
                            DigitToWord.ToWord();
                            break;
                        }
                    case 7:
                        {
                            Dangling_Else_Problem.PrintTheExercies();
                            Dangling_Else_Problem.PrintTheAnswer();                            
                            break;
                        }
                    case 8:
                        {
                            Ex7_Add_and_Triangle_I.PrintTheExercies();
                            Ex7_Add_and_Triangle_I.addInterval();
                            Ex7_Add_and_Triangle_I.printStar();
                            break;
                        }
                    case 9:
                        {
                            Ex8_Add_and_Triangle_II.PrintTheExercies();
                            Ex8_Add_and_Triangle_II.addInterval();
                            Ex8_Add_and_Triangle_II.printStar();
                            break;
                        }
                    case 10:
                        {
                            EX9_Bad_Loop.PrintTheExercies();
                            EX9_Bad_Loop.PrintTheAnswer();
                            break;
                        }
                    case 11:
                        {
                            Ex10_Debug_I.PrintTheExercies();
                            Ex10_Debug_I.PrintTheAnswer();
                            break;
                        }
                    case 12:
                        {
                            Ex11_Multiplication_Table.PrintTheExercies();
                            Ex11_Multiplication_Table.multiplicationTable();
                            break;
                        }
                    case 13:
                        {
                            Ex12_Matrix.PrintTheExercies();
                            Ex12_Matrix.matrix();
                            break;
                        }
                    case 14:
                        {
                            Ex13_Divisible_By2_or_3.PrintTheExercies();
                            Ex13_Divisible_By2_or_3.Display();
                            break;
                        }
                    case 15:
                        {
                            Ex14_Leap_Year.PrintTheExercies();
                            Ex14_Leap_Year.display();
                            break;
                        }
                    case 16:
                        {
                            Ex15_Even_num.PrintTheExercies();
                            Ex15_Even_num.display();
                            break;
                        }
                    case 17:
                        {
                            Ex16_Num_Contain_3.PrintTheExercies();
                            Ex16_Num_Contain_3.display();
                            break;
                        }
                    case 18:
                        {
                            Ex17_Sum_of_Digits.PrintTheExercies();
                            Ex17_Sum_of_Digits.display();
                            break;
                        }
                    case 19:
                        {
                            Ex18_1st_and_Last.PrintTheExercies();
                            Ex18_1st_and_Last.printFirstLastDigit();
                            break;
                        }
                    case 20:
                        {
                            Ex19_Even_Digits.PrintTheExercies();
                            Ex19_Even_Digits.display();
                            break;
                        }
                    case 21:
                        {
                            Ex20_product_Of_Digit.PrintTheExercies();
                            Ex20_product_Of_Digit.display();
                            break;
                        }
                    case 22:
                        {
                            Ex21_Check_Sorte.PrintTheExercies();
                            Ex21_Check_Sorte.display();
                            break;
                        }
                    case 23:
                        {
                            Ex22_Frequency_Of_Element.PrintTheExercies();
                            Ex22_Frequency_Of_Element.printFrequency();
                            break;
                        }
                    case 24:
                        {
                            Ex23_max_min.PrintTheExercies();
                            Ex23_max_min.printMaxMin();
                            break;
                        }
                    case 25:
                        {
                            Ex24_Array_Even_Odd.PrintTheExercies();
                            Ex24_Array_Even_Odd.printEvenOdd();
                            break;
                        }
                    case 26:
                        {
                            Ex25_Second_Larg_Element.PrintTheExercies();
                            Ex25_Second_Larg_Element.printSecondMax();
                            break;
                        }
                    case 27:
                        {
                            Ex26_Count_Word.PrintTheExercies();
                            Ex26_Count_Word.countWord();
                            break;
                        }
                    case 28:
                        {
                            Ex27_Reverse_Order.PrintTheExercies();
                            Ex27_Reverse_Order.reverseOrder();
                            break;
                        }
                    case 29:
                        {
                            Ex28_Capitalizing_Word.PrintTheExercies();
                            Ex28_Capitalizing_Word.capitalizingWord();
                            break;
                        }
                    case 30:
                        {
                            Ex29_Palindrome.PrintTheExercies();
                            Ex29_Palindrome.palindrome();
                            break;
                        }

                    default:
                        Console.WriteLine("Incorect input! please try again");
                        break;
                }


            } while(i != 0);

        }
        static long unicId(AppropriateVariable[] employees, int index)
        {
            long min = 27560000L;
            long max = 27569999L;
            long number;

            bool isEmployeIdExist = false;
            do
            {
                number = Random.Shared.NextInt64(min, max + 1);
                for (int i = 0; i <= index; i++)
                {
                    if (employees[index] != null)
                    {
                        if (number == employees[index].id)
                            isEmployeIdExist = true;
                    }
                }

            } while (isEmployeIdExist);


            return number;
        }
    }
}
