
using System;

class Program
{
    static void Main(string[] args)
    {
        MathAssignment math = new MathAssignment(
            "Roberto Rodriguez",
            "Fractions",
            "7.3",
            "8-19");

        Console.WriteLine(math.GetSummary());
        Console.WriteLine(math.GetHomeworkList());

        WritingAssignment history = new WritingAssignment(
            "Mary Waters",
            "European History",
            "The Causes of World War II by Mary Waters");

        Console.WriteLine(history.GetSummary());
        Console.WriteLine(history.GetWritingInformation());
    }
}
