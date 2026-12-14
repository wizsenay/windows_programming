using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Grade_calc
    {
        float numberGrade;
        char letterGrade;

        public char ToGrade(float numGrade)
        {
            if (numGrade < 0 || numGrade > 100)
                return 'Z';
            else if (numGrade < 101 && numGrade >= 90)
                return 'A';
            else if (numGrade < 90 && numGrade >= 80)
                return 'B';
            else if (numGrade < 80 && numGrade >= 70)
                return 'C';
            else if (numGrade < 70 && numGrade >= 60)
                return 'D';
            else
                return 'F';
        }

        public void setGrade(float numGread)
        {
            this.numberGrade = numGread;
            this.letterGrade = ToGrade(this.numberGrade);
        }

        public void userInput()
        {
            Console.Write("\nPleas Enter the Number Grade: ");
            setGrade(float.Parse(Console.ReadLine()));
        }

        public void display()
        {
            if (this.letterGrade != 'Z')
                Console.WriteLine($"The equivalen Grade for {this.numberGrade} is {this.letterGrade}");
            else
                Console.WriteLine("Incorect input!, pleas insert a number b/n 0 and 101");
        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies4]------------------
                Input a numeric grade and convert to letter grade
                    [90 .. 101)		A
                    [80 .. 90)		B
                    [70 .. 80)		C
                    [60 .. 70)		D
                    otherwise  		F

                """);
        }
    }
}
