using System;
using System.Collections.Generic;
using System.Text;

namespace ch4_Exception_Handling
{
    internal class Ex10_self_nullReferenceEx
    {
        public static void nullReferenceEx()
        {
            try
            {
                string name = null;

                Console.WriteLine(name.Length);
            }
            catch (NullReferenceException e)
            {
                Console.WriteLine("Error: Object is null!");
                Console.WriteLine(e.Message);
            }
        }
    }
}
