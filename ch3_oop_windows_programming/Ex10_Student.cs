using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{
    class Student
    {
        public static int StudentCount = 0;
        string fullName;
        string course;
        string subject;
        string university;
        string email;
        string phoneNumber;

        public Student(string fullName, string course, string sub, string uv, string email, string pNumber)
        {
            this.fullName = fullName;
            this.course = course;
            this.email = email;
            this.subject = sub;
            this.university = uv;
            this.phoneNumber = pNumber;

            StudentCount++;
        }

        public Student(string fullName, string uv, string email, string pNumber)
        {
            this.fullName = fullName;            
            this.email = email;            
            this.university = uv;
            this.phoneNumber = pNumber;

            StudentCount++;
        }

        public Student(string fullName, string uv)
        {
            this.fullName = fullName;            
            this.university = uv;

            StudentCount++;
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public string Course
        {
            get { return course; }
            set { course = value; }
        }

        public string Subject
        {
            get { return subject; }
            set { subject = value; }
        }

        public string University
        {
            get { return university; }
            set { university = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        public void DisplayInformation()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Full Name: {FullName}");
            Console.WriteLine($"Course: {Course}");
            Console.WriteLine($"Subject: {Subject}");
            Console.WriteLine($"University: {University}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Phone Number: {PhoneNumber}");
            Console.WriteLine("----------------------------");
        }
    }

    public class TestStudent
    {
        public static void testStudent()
        {            
            Student student1 = new Student("abel lema", "unity university", "abel@gmail.com", "+251-911-23-43-43");
            
            Student student2 = new Student("Abebe Kebede", "AASTU university");            
            
            Student student3 = new Student(
                "Bereket G/medin",
                "Computer Science",
                "C# Programming",
                "Addis Ababa University",
                "bereket@example.com",
                "+251-911-23-43-43"
            );
            
            student1.DisplayInformation();
            student2.DisplayInformation();            
            student3.DisplayInformation();
            
            Console.WriteLine(
                $"Total Students Created: {Student.StudentCount}"
            );
        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies10: Student]-------------------
                1. Define a class Student, which contains the following information about students: full name, course, subject, university, e-mail and phone number. 

                2. Declare several constructors for the class Student, which have different lists of parameters (for complete information about a student or part of it). 

                3. Modify the current source code of Student class so as to encapsulate the data in the class using C# properties

                4. Add a static field for the class Student, which holds the number of created objects of this class.

                5. Add a method in the class Student, which displays complete information about the student.

                6. Write a class StudentTest, which demonstrates the functionality of the class Student.
                
                -------------------------------------------------------------

                """);
        }
    }
}
