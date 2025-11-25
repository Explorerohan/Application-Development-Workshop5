class Program
{
    static void Main()
    {
        Printer printer = new Printer();

        printer.Print("Rohan Rai");
        printer.Print(0312);
        printer.Print("Repeat me", 3);
    }
}