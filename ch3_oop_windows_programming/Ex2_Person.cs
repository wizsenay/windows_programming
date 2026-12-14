using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Person
    {
        string name;
        int age;

        public Person(string name, int age) 
        {
            this.name = name;
            this.age = age;
        }

        public void PrintData()
        {
            Console.WriteLine($"\nName:{name} and Age:{age}\n");
        }
    }

    class TestPerson
    {
        public static void addPerson()
        {            

            Console.Write("Enter the name of person1: ");
            string name1  = Console.ReadLine();

            Console.Write("Enter the age of person1: ");
            int age1 = int.Parse(Console.ReadLine());

            Console.Write("Enter the name of person2: ");
            string name2 = Console.ReadLine();

            Console.Write("Enter the age of person2: ");
            int age2 = int.Parse(Console.ReadLine());


            Person p1 = new Person(name1, age1);
            Person P2 = new Person(name2, age2);

            p1.PrintData();
            Console.WriteLine("------------");
            P2.PrintData();

            

        }
        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies2: Person Class]-------------------
                    Create a class “Person", with an attribute “name” and “age”,  a constructor that sets the attributes, and a method “PrintData" to display “Name: xxxx and Age: xxxx. (instead of xxxx, it will show the real name and age). 
                
                    Write a second class to test your Person class: TestClass. 
                        -> Create two instances of the "Person" class, set their attributes using the constructor.
                        -> Print persons’ name and age using PrintData method.
                -------------------------------------------------------------

                """);
        }
    }
}
