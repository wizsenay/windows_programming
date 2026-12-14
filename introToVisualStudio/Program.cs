{
    Console.WriteLine("\nWhat is your name?");
    var name = Console.ReadLine();
    Console.WriteLine("Hello, World");
}

static void Main(string[] args)
{
    // unsortedWord is a string array.
    string[] unsortedWord = {
    "the",
    "quick",
    "brown",
    "fox",
    "jumps"
};

    string[] moreWords = {
    "over",
    "the",
    "lazy",
    "dog"
};

    // Alphabetically sort the words.
    IEnumerable<string> query = from word in unsortedWord
                                orderby word
                                select word;

    foreach (string str in query)
    {
        Console.WriteLine(str);
    }
}