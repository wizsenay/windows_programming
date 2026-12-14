using System;
using System.Collections.Generic;
using System.Text;

namespace Windows_programming
{
    internal class AppropriateVariable
    {
        public long id;
        public string Fristname;
        public string LastName;
        public int age;
        public char gender;

        public AppropriateVariable(long id, string fName, string lName, int age, char gender)
        {
            this.id = id;
            this.Fristname = fName;
            this.LastName = lName;
            this.age = age;
            this.gender = gender;
        }        

        public static void PrintTheExercies()
        {
            Console.WriteLine("""  
                
                --------------------[Exercies2]---------------------
                    -> A company dealing with marketing wants to keep a data record of its employees. Each record should have the following characteristic – first name, last name, age, gender (‘m’ or ‘f’) and unique employee number (27560000 to 27569999).
                    -> Declare appropriate variables needed to maintain the information for an employee by using the appropriate data types and attribute names.
                
                """);
        }        



    }
}
