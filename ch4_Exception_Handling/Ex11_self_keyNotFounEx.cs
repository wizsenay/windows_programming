using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex11_self_keyNotFounEx
    {
        public static void keynotfoundex()
        {
            try
            {
                Dictionary<int, string> students = new Dictionary<int, string>();

                students.Add(1, "Abebe");
                students.Add(2, "Kebede");

                Console.WriteLine(students[3]);
            }
            catch (KeyNotFoundException e)
            {
                Console.WriteLine("Error: Student ID not found!");
                Console.WriteLine(e.Message);
            }
        }
    }
}
