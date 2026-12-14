using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ch3_oop_windows_programming
{    
    public abstract class BankAccount
    {        
        private string accountNumber;
        private double balance;
       
        public BankAccount(string accountNumber, double balance)
        {
            this.accountNumber = accountNumber;
            this.balance = balance;
        }
       
        public string AccountNumber
        {
            get { return accountNumber; }
            set { accountNumber = value; }
        }

        public double Balance
        {
            get { return balance; }
            protected set { balance = value; }
        }

        public abstract void Deposit(double amount);
        public abstract void Withdraw(double amount);
    }
    
    public class SavingsAccount : BankAccount
    {        
        private double amount;
       
        public SavingsAccount(string accountNumber, double balance)
            : base(accountNumber, balance)
        {
            amount = 0;
        }
        
        public double Amount
        {
            get { return amount; }
            set { amount = value; }
        }
       
        public override void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be positive.");
            }
        }
        
        public override void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
            }
            else if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance!");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
            }
        }
    }
    
    public class TestBank
    {
        public static void testBankAcc()
        {
            SavingsAccount account =
                new SavingsAccount("10001", 5000);

            Console.WriteLine("Account Number: " + account.AccountNumber);
            Console.WriteLine("Initial Balance: " + account.Balance);

            account.Deposit(1000);
            account.Withdraw(2000);

            Console.WriteLine("Final Balance: " + account.Balance);
        }

        public static void PrintTheExercies()
        {
            Console.WriteLine("""

                -----------------[Exercies14: Bank Account]-------------------
                Define an abstract class Shape with abstract method CalculateSurface() and fields width and height. 
               
                Define two additional classes for a triangle and a rectangle, which implement CalculateSurface(). This method has to return the areas of the rectangle (height*width) and the triangle (height*width/2). 
                
                Define a class for a circle with an appropriate constructor, which initializes the two fields (height and width) with the same value (the radius) and implement the abstract method for calculating the area. 
                
                Create three different shapes (rectangle, triangle, circle) and calculate the area of each shape.
                
                -------------------------------------------------------------

                """);
        }
    }

}
