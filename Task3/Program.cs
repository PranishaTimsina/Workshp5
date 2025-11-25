namespace Task3;

class Program
{
    static void Main()
    {
        Printer printer = new Printer();
        printer.Print("Hello World");
        printer.Print(42);
        printer.Print("Repeat", 3);


        NepaliTeacher nepaliTeacher = new NepaliTeacher { Name = "Ram" };
        EnglishTeacher englishTeacher = new EnglishTeacher { Name = "John" };

        nepaliTeacher.Teaching();
        nepaliTeacher.SalaryInfo();

        englishTeacher.Teaching();
        englishTeacher.SalaryInfo();
    }
}