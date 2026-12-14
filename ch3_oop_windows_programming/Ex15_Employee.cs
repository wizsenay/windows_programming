using System;
using System.Collections.Generic;
using System.Text;

namespace ch3_oop_windows_programming
{

    public abstract class Employee2
    {        
        private string name;
        private double baseSalary;

        
        public Employee2(string name, double baseSalary)
        {
            this.name = name;
            this.baseSalary = baseSalary;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double BaseSalary
        {
            get { return baseSalary; }
            set { baseSalary = value; }
        }
        
        public abstract double CalculateSalary();

        public abstract void DisplayInfo();
    }

    public class Manager2 : Employee2
    {        
        private double bonus;
        
        public Manager2(string name, double baseSalary, double bonus)
            : base(name, baseSalary)
        {
            this.bonus = bonus;
        }

        public double Bonus
        {
            get { return bonus; }
            set { bonus = value; }
        }
        
        public override double CalculateSalary()
        {
            return BaseSalary + bonus;
        }
        
        public override void DisplayInfo()
        {
            Console.WriteLine("Manager Information");
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Base Salary: " + BaseSalary);
            Console.WriteLine("Bonus: " + bonus);
            Console.WriteLine("Total Salary: " + CalculateSalary());
        }
    }


    public class Programmer : Employee2
    {        
        private double overTimeHour;
        private double hourlyRate;
        
        public Programmer(string name, double baseSalary,
                          double overTimeHour, double hourlyRate)
            : base(name, baseSalary)
        {
            this.overTimeHour = overTimeHour;
            this.hourlyRate = hourlyRate;
        }
        
        public double OverTimeHour
        {
            get { return overTimeHour; }
            set { overTimeHour = value; }
        }

        public double HourlyRate
        {
            get { return hourlyRate; }
            set { hourlyRate = value; }
        }
        
        public override double CalculateSalary()
        {
            return BaseSalary + (overTimeHour * hourlyRate);
        }
        
        public override void DisplayInfo()
        {
            Console.WriteLine("Programmer Information");
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("Base Salary: " + BaseSalary);
            Console.WriteLine("Overtime Hours: " + overTimeHour);
            Console.WriteLine("Hourly Rate: " + hourlyRate);
            Console.WriteLine("Total Salary: " + CalculateSalary());
        }
    }
    
    public class TestEmployee2
    {
        public static void testEmployee2()
        {
            Manager2 manager = new Manager2("Abebe", 30000, 5000);

            Programmer programmer =
                new Programmer("Kebede", 20000, 10, 200);

            manager.DisplayInfo();

            Console.WriteLine();

            programmer.DisplayInfo();
        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies15: Employee]-------------------
                Write a C# program to create an abstract class Employee with abstract methods calculateSalary() and displayInfo(). Add name and base salary attributes.
                    -> Create subclasses Manager and Programmer that extend the Employee class and implement the respective methods to calculate salary and display information for each role.
                    
                    -> Include one private attribute bonus in Manager class and calculate salary by adding base salary with bonus.
                    
                    -> Include two private attributes over time hour and hourly rate in Programmer class and calculate salary by adding base salary with product of over time hours and hourly rate.
                    
                    ->Use appropriate constructor and properties for each class.
                
                -------------------------------------------------------------

                """);
        }
    }

}
