using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex12_self_argumentEX
    {
        static void CheckAge(int age)
        {
            if (age < 0)
            {
                throw new ArgumentException("Age cannot be negative!");
            }

            Console.WriteLine("Age: " + age);
        }

        public static void argumentEx()
        {
            try
            {
                CheckAge(-5);
            }
            catch (ArgumentException e)
            {
                Console.WriteLine("Invalid argument!");
                Console.WriteLine(e.Message);
            }
        }
    }
}
