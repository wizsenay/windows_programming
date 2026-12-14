using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Month
    {
        private int monthNumber;

        public int MonthNumber
        {
            get { return monthNumber; }
            set { monthNumber = value; }
        }

        public string GetMonthName()
        {
            string[] months =
            {
            "January", "February", "March",
            "April", "May", "June",
            "July", "August", "September",
            "October", "November", "December"
        };

            if (monthNumber >= 1 && monthNumber <= 12)
            {
                return months[monthNumber - 1];
            }

            return "Invalid month";
        }

        public int GetNumberOfDays()
        {
            switch (monthNumber)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    return 31;

                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;

                case 2:
                    return 28;

                default:
                    return 0;
            }
        }        
        public string DisplayDetail()
        {
            return $"{GetMonthName()} has {GetNumberOfDays()} days.";
        }
    }

    public class TestMonth
    {
        public static void testMonth()
        {
            Console.Write("Enter month number (1-12): ");
            int input = int.Parse(Console.ReadLine());


            Month month = new Month();

            month.MonthNumber = input;

            if (input >= 1 && input <= 12)
            {
               Console.WriteLine(month.DisplayDetail());
            }
            else
            {
                Console.WriteLine("Invalid month number!");
            }                        
        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies9: Month]-------------------
                Create a Month class that has a single data member of (private) month number. 
                    Create a public properties for month number variable.
                    Include a member method that returns the name of the month and another method that returns the number of days in the month. 
                    The DisplayDetail( ) method should return the name and number of days. 
                    Write a second class to test your Month class (TestMonth). 
                    The second class should allow the user to input a month number. 
                    Display the name of the month associated with the number entered and the number of days in that month. For this exercise, use 28 for February. If the user inputs an invalid entry, display an appropriate message.
                
                
                -------------------------------------------------------------

                """);
        }
    }
}
