Console.WriteLine("Enrer your name: ");
String name = Console.ReadLine() ?? "";

VbPrinterLibrary.NamePrinter printer = new VbPrinterLibrary.NamePrinter();

printer.PrintName(name);