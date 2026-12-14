using System;


using ch3_oop_windows_programming;

namespace ch3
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
                =================[ C# CHAPTER 3 EXERSICES ]====================
                *****************************************************
                
                Which exercise would you like to See?
                    1. Ex-1   - Create House
                    2. Ex-2   - Person Class
                    3. Ex-3   - Find5
                    4. Ex-4   - Circle
                    5. Ex-5   - Check If Possible
                    6. Ex-6   - Same Rightmost Digit
                    7. Ex-7   - Rectangle
                    8. Ex-8   - Near to 100
                    9. Ex-9   - Month Class
                    10. Ex-10 - Student Class
                    11. Ex-11 - Human Class
                    12. Ex-12 - Member Class
                    13. Ex-13 - Shape
                    14. Ex-14 - Bank Account
                    15. Ex-15 - Employee

                TO EXIT FROM THE PROGRAM ENTER 0
                
                please enter your preference: 
                """);
                i = int.Parse(Console.ReadLine());

                switch (i)
                {                    
                    case 1:
                        TestHouse.PrintTheExercies();
                        TestHouse.createHouse();
                        break;
                    case 2:
                        TestPerson.PrintTheExercies();
                        TestPerson.addPerson();
                        break;
                    case 3:
                        TestProgram3.PrintTheExercies();
                        TestProgram3.testProgram3();
                        break;
                    case 4:
                        TestCircle.PrintTheExercies();
                        TestCircle.testCircle();
                        break;
                    case 5:
                        TestProgram5.PrintTheExercies();
                        TestProgram5.testProgram5();
                        break;
                    case 6:
                        TestProgram6.PrintTheExercies();
                        TestProgram6.testProgram6();
                        break;
                    case 7:
                        TestProgram7.PrintTheExercies();
                        TestProgram7.testProgram7();
                        break;
                    case 8:
                        TestProgram8.PrintTheExercies();
                        TestProgram8.testProgram8();
                        break;
                    case 9:
                        TestMonth.PrintTheExercies();
                        TestMonth.testMonth();
                        break;
                    case 10:
                        TestStudent.PrintTheExercies();
                        TestStudent.testStudent();
                        break;
                    case 11:
                        TestHuman.PrintTheExercies();
                        TestHuman.testHuman();
                        break;
                    case 12:
                        TestMenber.PrintTheExercies();
                        TestMenber.testMenber();
                        break;
                    case 13:
                        TestShape.PrintTheExercies();
                        TestShape.testShape();
                        break;
                    case 14:
                        TestBank.PrintTheExercies();
                        TestBank.testBankAcc();
                        break;
                    case 15:
                        TestEmployee2.PrintTheExercies();
                        TestEmployee2.testEmployee2();
                        break;
                    default:
                        Console.WriteLine("Incorect input! please try again");
                        break;
                }


            } while (i != 0);

        }                          
    }
}
