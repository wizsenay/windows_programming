using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class Rectangle
    {
        double length;
        double width;

        public void Acceptdetails(double len = 4.5, double wid = 3.5)
        {
            length = len;
            width = wid;
        }

        public double GetArea()
        {
            return length * width;
        }

        public void Display()
        {
            Console.WriteLine($"{length} * {width} = {GetArea()}");
            Console.WriteLine($"Length = {length}, width = {width}, area = {GetArea()}");
        }
    }
}
