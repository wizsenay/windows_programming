using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    ///<summary>
    ///Add class containing method for addition
    /// </summary>
    ///
    internal class Add
    {                 
        ///<summary>
        ///Result method for getting result
        /// </summary>
        /// <param name="i">First No.</param>
        /// <param name="j">second No.</param>
        /// <returns>returns int which is the sum of two No.</returns>
        /// 
        public int result(int i, int j)
        {
            return i + j;
        }        
    }

    class Test
    {
        static void testAdd()
        {
            Add a = new Add();
            int temp = a.result(3, 4);
        }
    }
}
