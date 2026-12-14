using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    public abstract class Shape
    {
        
        protected double width;
        protected double height;

        
        public Shape(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        
        public abstract double CalculateSurface();
    }


    public class Rectangle : Shape
    {
        public Rectangle(double width, double height)
            : base(width, height)
        {
        }

        public override double CalculateSurface()
        {
            return width * height;
        }
    }


    public class Triangle : Shape
    {
        public Triangle(double width, double height)
            : base(width, height)
        {
        }

        public override double CalculateSurface()
        {
            return (width * height) / 2;
        }
    }


    public class Circle2 : Shape
    {
        public Circle2(double radius)
            : base(radius, radius)
        {
        }

        public override double CalculateSurface()
        {
            return Math.PI * width * height;
        }
    }

    public class TestShape
    {
        public static void testShape()
        {
            
            Rectangle rectangle = new Rectangle(10, 5);

            
            Triangle triangle = new Triangle(10, 5);

            
            Circle2 circle = new Circle2(5);

            
            Console.WriteLine("Rectangle Area: " +
                rectangle.CalculateSurface());

            Console.WriteLine("Triangle Area: " +
                triangle.CalculateSurface());

            Console.WriteLine("Circle Area: " +
                circle.CalculateSurface());
        }



        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies13: SHAPE]-------------------
                Define an abstract class Shape with abstract method CalculateSurface() and fields width and height. 
               
                Define two additional classes for a triangle and a rectangle, which implement CalculateSurface(). This method has to return the areas of the rectangle (height*width) and the triangle (height*width/2). 
                
                Define a class for a circle with an appropriate constructor, which initializes the two fields (height and width) with the same value (the radius) and implement the abstract method for calculating the area. 
                
                Create three different shapes (rectangle, triangle, circle) and calculate the area of each shape.
                
                -------------------------------------------------------------

                """);
        }
    }
}
