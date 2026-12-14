using System;
namespace HelloEthiopiaApplication
{
    class HelloEthiopia
    {
        //static void Main(string[] args)
        //{
        //    /* my first program in c# */
        //    Console.WriteLine("Hello Ethiopia");
        //    Console.ReadKey();
        //}

        static void Main(string[] args)
        {
            //to print any thing to the console we use Console.WriteLine() method
            Console.WriteLine("Hello, world!");

            /*  we can pass multiple values to console.WriteLine() by separating them with commas,
                C# automatically inserts a space between each item
             */
            Console.WriteLine("Hello", "Ethiopia");

            //escape characrers
            Console.WriteLine("Lien1\nLine2");    // '\n': add new line
            Console.WriteLine("Name:\tAlex");     // '\t': add tab
            Console.WriteLine("path:C\\Users");   // '\\': print a literal backslash
            Console.WriteLine("She said, \"Hi\"");// '\"': print double quote

            //Console.Writeline() VS Console.Write()
            Console.Write("every thing");
            Console.Write("is");
            Console.Write("in one Line \n");//the above will print like: 'every thing is in one line'

            Console.WriteLine("there is an end, ");
            Console.WriteLine("don't follow me, i'll let you to go to deeper");
            /*  The out put of the above two lines will looks like:
             *      'there is an end, 
             *      don't follow me, i'll let you to go to deeper'
             *   
             *   The different b/n Writeline and Write is writeline add a new line to the ende but wirte jut keep that the samme line
             */

            //READ A USER INPUT
            Console.Write("Enter your favorite color: ");
            string favoriteColor = Console.ReadLine();
            Console.WriteLine("Oh, I love "+favoriteColor+" too!");


            //Manipulate Strings
            //  1. concatination
            string first = "conca";
            string last = "tination";
            Console.WriteLine(first + last + " :)");

            //  2. String Interpolation
            string interpolation = "string interpolation";
            Console.WriteLine($"A cleaner, modern way to combine strings and variables is with, {interpolation}!");

            // 3. Some String methods
            string uppercase = "uppercase".ToUpper();
            string LOWERCASE = "LOWERCASE".ToLower();

            Console.WriteLine($"we can convert text to {uppercase} using .Touper method and {LOWERCASE} using .ToLower method");

            string orignalWord = "bat";
            string replacedWord = orignalWord.Replace("b", "c");
            Console.WriteLine($"we can replace characters using the Replace() Method like: {orignalWord} to {replacedWord}");

            string konwingLength = "how mach character do you think i contain: ";
            Console.WriteLine($"{konwingLength}\n am almost {konwingLength.Length} characters");           
        }

    }

}