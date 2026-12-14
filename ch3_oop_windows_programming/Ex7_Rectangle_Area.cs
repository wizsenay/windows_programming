using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Program7
    {
        private int length;
        private int width;

        public Program7(int length, int width)
        {
            this.length = length;
            this.width = width;
        }

        public int getLenght() 
        {  
            return length;
        }

        public int getWidth()
        {
            return width;
        }

        public void setLenght(int length)
        {
            this.length=length;
        }

        public void setWidth(int width)
        {
            this.width=width;
        }

        public int calculateArea()
        {
            return (this.length * this.width);
        }

    }

    class TestProgram7
    {
        public static void testProgram7()
        {
            Console.Write("Enter the lenght of the rectangle: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the width of the rectangle: ");
            int num2 = int.Parse(Console.ReadLine());
            


            Program7 rec = new Program7(num1, num2);

            int area = rec.calculateArea() ;
            int wid = rec.getWidth() ;
            int len = rec.getLenght() ;

            Console.WriteLine($"""

                *************************************
                The length of the rectangle is: {len}
                The width of the rectangle is: {wid}
                The area of the rectangle is: {area}

                """);
                

        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies7: Rectangle]-------------------
                Write a C# program to calculate the area of the rectangle.
                    Class names: Program7 , TestProgram7(Main method)
                    Attributes: length, width
                    Method: caculateArea, getLength, getWidth, setLength, setWidth
                
                    Sample Output:                                     
                        Enter the length of the rectangle: 6
                        Enter the width of the rectangle: 7
                        
                        ******************************
                        The length of the rectangle is: 6
                        The width of the rectangle is: 7
                        The area of the rectangle is: 42
                
                
                -------------------------------------------------------------

                """);
        }
    }
}
