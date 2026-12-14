using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    public class Member
    {        
        public string Name { get; set; }
        public int Age { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public double Salary { get; set; }
        
        public Member(string name, int age, string phoneNumber,
                      string address, double salary)
        {
            Name = name;
            Age = age;
            PhoneNumber = phoneNumber;
            Address = address;
            Salary = salary;
        }
        
        public void PrintSalary()
        {
            Console.WriteLine($"Salary: {Salary}");
        }
        
        public virtual void DisplayInformation()
        {
            Console.WriteLine($"""
            Name: {Name}
            Age: {Age}
            Phone Number: {PhoneNumber}
            Address: {Address}
            """);

            PrintSalary();
        }
    }

    public class Employee : Member
    {
        public string Specialization { get; set; }

        public Employee(string name, int age, string phoneNumber,
                        string address, double salary,
                        string specialization)
            : base(name, age, phoneNumber, address, salary)
        {
            Specialization = specialization;
        }

        public override void DisplayInformation()
        {
            base.DisplayInformation();

            Console.WriteLine($"Specialization: {Specialization}");
        }
    }

    public class Manager : Member
    {
        public string Department { get; set; }

        public Manager(string name, int age, string phoneNumber,
                       string address, double salary,
                       string department)
            : base(name, age, phoneNumber, address, salary)
        {
            Department = department;
        }

        public override void DisplayInformation()
        {
            base.DisplayInformation();

            Console.WriteLine($"Department: {Department}");
        }
    }

    class TestMenber
    {
        public static void testMenber()
        {            
            Employee employee = new Employee(
                "Abebe Kebede",
                25,
                "0912345678",
                "Addis Ababa",
                15000,
                "Software Development"
            );
            
            Manager manager = new Manager(
                "Marta Alemu",
                35,
                "0923456789",
                "Adama",
                30000,
                "Information Technology"
            );
            
            Console.WriteLine("===== EMPLOYEE INFORMATION =====");
            employee.DisplayInformation();

            Console.WriteLine();
            
            Console.WriteLine("===== MANAGER INFORMATION =====");
            manager.DisplayInformation();
        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies11: Human]-------------------
                Create a class named 'Member' having the following members: Name, Age, Phone number, Address, and Salary
                    It also has a method named ‘PrintSalary' which prints the salary of the members.
                
                Two classes 'Employee' and 'Manager' inherits the 'Member' class. 
                    The 'Employee' and 'Manager' classes have data members 'specialization' and 'department' respectively. 
                
                Now, assign name, age, phone number, address and salary to an employee and a manager by making an object of both of these classes and print the same.
                
                -------------------------------------------------------------

                """);
        }
    }


}
