using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class EX09_Slef_FileNotFound
    {
        public static void fillNotFoundEx()
        {
            try
            {
                string content = File.ReadAllText("st.txt");
                Console.WriteLine(content);
            }
            catch (FileNotFoundException e)
            {
                Console.WriteLine($"Error: File not found!");
                Console.WriteLine(e.Message);
            }
        }
    }
}
