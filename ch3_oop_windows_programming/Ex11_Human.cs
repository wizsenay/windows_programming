using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Transactions;

namespace ch3_oop_windows_programming
{
    class Human
    {
        protected string firstName;
        protected string lastName;

        public Human(string firstName, string lastName)
        {
            this.firstName = firstName;
            this.lastName = lastName;
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"""
                
                    First Name: {this.firstName}
                    Last Name: {this.lastName}                
                """);
        }
    }

    class Student2 : Human
    {
        protected float mark;

        public Student2(string firstName, string lastName, float mark) : base(firstName, lastName)
        {
            this.mark = mark;
        }

        public float Mark
        {
            get { return mark; }
            set { mark = value; }
        }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"""
                    Mark: {this.mark}
                """);
        }
    }

    class Worker : Human
    {
        protected float wage;
        protected float hoursWorked;

        public Worker(string firstName, string lastName, float wage, float hoursWorked) : base(firstName, lastName)
        {
            this.wage = wage;
            this.hoursWorked = hoursWorked;
        }

        public float Wage
        {
            get { return wage; }
            set { wage = value; }
        }

        public float HoursWorked
        {
            get { return hoursWorked; }
            set { hoursWorked = value; }
        }


        public float hourlyWage()
        {
            return this.wage * this.hoursWorked;
        }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"""
                    Wage: {this.wage}
                    Hourly Worked: {this.hoursWorked}
                    Hourly Wage: {this.hourlyWage()}
                """);
        }
    }

    public class TestHuman
    {
        public static void testHuman()
        {
            Human[] humans = new Human[100];
            Student2[] students = new Student2[100];
            Worker[] workers = new Worker[100];

            int hIndex = 0, sIndex = 0, wIndex = 0;


            int input;
            do
            {
                Console.Write("""
                    what do you want to do
                        1. Add
                        2. See
                        3. BACK
                    Enter your choice: 
                    """);
                input = int.Parse(Console.ReadLine());



                switch (input) {
                    case 1:
                        Console.Write("""
                            what do you want to add
                            1. Human
                            2. Student
                            3. Worker
                            Enter your choice: 
                            """);
                        int choice = int.Parse(Console.ReadLine());
                        switch (choice)
                        {
                            case 1:

                                Console.WriteLine("Creating new person");
                                Console.Write("Enter First Name: ");
                                string fName = Console.ReadLine();
                                Console.Write("Enter First Name: ");
                                string lName = Console.ReadLine();

                                Console.WriteLine("...On Progress...");
                                Human h = new Human(fName, lName);
                                Console.WriteLine("  completed :) \n sucssefuly add");

                                humans[hIndex] = h;
                                hIndex++;
                                break;
                            case 2:

                                Console.WriteLine("Creating new Student");
                                Console.Write("Enter First Name: ");
                                string fN = Console.ReadLine();
                                Console.Write("Enter First Name: ");
                                string lN = Console.ReadLine();
                                Console.Write("Enter The mark: ");
                                String m = Console.ReadLine();
                                float mark;
                                float.TryParse(m, out mark);

                                Console.WriteLine("...On Progress...");
                                Student2 st = new Student2(fN, lN, mark);
                                Console.WriteLine("  completed :) \n sucssefuly add");
                                Human hs = st;

                                students[sIndex] = st;
                                sIndex++;

                                humans[hIndex] = hs;
                                hIndex++;
                                break;
                            case 3:
                                string fNa, lNa;
                                Console.WriteLine("Creating new person");
                                Console.Write("Enter First Name: ");
                                fNa = Console.ReadLine();
                                Console.Write("Enter First Name: ");
                                lNa = Console.ReadLine();
                                Console.Write("Enter The wage: ");
                                String w = Console.ReadLine();
                                Console.Write("Enter The Hours Worked: ");
                                String hourW = Console.ReadLine();

                                float wedg;
                                float.TryParse(w, out wedg);
                                float hoursWork;
                                float.TryParse(hourW, out hoursWork);

                                Console.WriteLine("...On Progress...");
                                Worker wrk = new Worker(fNa, lNa, wedg, hoursWork);
                                Console.WriteLine("  completed :) \n sucssefuly add");
                                Human hw = wrk;

                                workers[wIndex] = wrk;
                                wIndex++;

                                humans[hIndex] = hw;
                                hIndex++;
                                break;
                            default:
                                Console.WriteLine("Incorect input!");
                                break;
                        }
                        break;
                    case 2:
                        Console.Write("""
                            what do you want to see
                            1. Human
                            2. Student
                            3. Worker
                            Enter your choice: 
                            """);
                        int ch = int.Parse(Console.ReadLine());
                        switch (ch)
                        {
                            case 1:
                                for (int i = 0; i < hIndex; i++)
                                {
                                    Console.WriteLine("-----------------");
                                    humans[i].DisplayInfo();
                                }
                                break;
                            case 2:
                                for (int i = 0; i < sIndex; i++)
                                {
                                    Console.WriteLine("-----------------");
                                    students[i].DisplayInfo();
                                }
                                break;
                            case 3:
                                for (int i = 0; i < wIndex; i++)
                                {
                                    Console.WriteLine("-----------------");
                                    workers[i].DisplayInfo();
                                }
                                break;
                            default:
                                Console.WriteLine("Incorect Input!");
                                break;
                        }
                        break;
                    case 3:
                        break;
                    default:
                        Console.WriteLine("Incorect input please try again");
                        break;
                }

            } while (input != 3);
        }    

       public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies11: Human]-------------------
                Define a class Human with properties "first name" and "last name". Define the class Student inheriting Human, which has the property "mark". Define the class Worker inheriting Human with the property "wage" and "hours worked". Implement a "calculate hourly wage" method, which calculates a worker’s hourly pay rate based on wage and hours worked. Write the corresponding constructors and encapsulate all data in properties.                
                -------------------------------------------------------------

                """);
        }
    }
}
