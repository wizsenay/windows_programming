using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Circle
    {
        private double radius = 1.0;
        private string color = "red";

        public Circle() { }
        public Circle(double radius)
        {
            this.radius = radius;            
        }
        public Circle(double radius, string color)
        {
            this.radius = radius;
            this.color = color;
        }

        public double getPerimeter()
        {
            return 2*Math.PI*this.radius;
        }

        public double getArea()
        {
            return Math.PI * Math.Pow(this.radius,2);
        }


    }

    class TestCircle
    {
        public static void testCircle()
        {
            Console.Write("Enter the radius: ");
            double r = double.Parse(Console.ReadLine());

            Console.Write("Enter the color: ");
            string col = Console.ReadLine();

            Circle cir = col == null? new Circle(r): new Circle(r,col);

            Console.WriteLine($"\nThe Area of The Circle is: {cir.getArea()}\n" +
                $"The Primeter of The Circle is: {cir.getPerimeter()}");
        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies3: Find5]-------------------
                Create a class called ‘Circle’, which contains the following:
                    Two private instance variables: radius (of the type double) and color (of the type String), with default value of 1.0 and "red", respectively (use the constructors to set the values).
                
                    Two overloaded constructors - a default constructor with no argument, and a constructor which takes a double argument for radius.
                
                    Two public methods: getPerimeter() and getArea(), which return the perimeter(2πr) and area(πr2) of this instance, respectively.

                Write a test class called TestCircle which demonstrate the Circle class.
                
                -------------------------------------------------------------

                """);
        }
    }
}
