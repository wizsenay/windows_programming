using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;

namespace ch3_oop_windows_programming
{
    class House
    {
        float length;
        float width;
        float area;

        public House(float length, float width)
        {
            this.length = length;
            this.width = width;
            findArea();
        }

        private void findArea()
        {
            area = width * length;
        }

        public void showData()
        {
            Console.WriteLine($"\nI am a house, my area is {area}.");
        }

     }

    class TestHouse
    {

        public static void createHouse()
        {
            Console.Write("Enter the lenght: ");
            int length = int.Parse(Console.ReadLine());

            Console.Write("Enter the width: ");
            int width = int.Parse(Console.ReadLine());

            Console.WriteLine("Creating your home...");            
            Console.WriteLine("...In progress...");
            House h = new House(length, width);
            h.showData();
        }


        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies1]------------------
                    Create a class "House", with an attribute “length”, “width”,  "area", a constructor that sets the attributes, and a method "ShowData" to display "I am a house, my area is xxx m2 (instead of xxx, it will show the real surface). 
                
                    Write a second class to test your House class: TestClass. 
               
                    The second class should allow the user to input length and width of the house. 
                
                    Display the area of the house using ShowData method.
                
                """);
        }

    }
}
