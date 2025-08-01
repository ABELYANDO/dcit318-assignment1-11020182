// See https://aka.ms/new-console-template for more information
using System;

class GradeCalculator
{
    static void Main()
    {
        Console.Write("Enter your grade (0-100): ");
        int grade = Convert.ToInt32(Console.ReadLine());

        if (grade >= 90)
        {
            Console.WriteLine("Letter Grade: A");
        }
        else if (grade >= 80)
        {
            Console.WriteLine("Letter Grade: B");
        }
        else if (grade >= 70)
        {
            Console.WriteLine("Letter Grade: C");
        }
        else if (grade >= 60)
        {
            Console.WriteLine("Letter Grade: D");
        }
        else
        {
            Console.WriteLine("Letter Grade: F");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
