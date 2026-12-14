using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex13_self_ioEx
    {
        public static void ioEx()
        {
            try
            {
                using (FileStream file = new FileStream(
                    "student.txt", FileMode.Open))
                {
                    file.WriteByte(65);
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("An input/output error occurred!");
                Console.WriteLine(e.Message);
            }
        }
    }
}
