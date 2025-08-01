// See https://aka.ms/new-console-template for more information
using System;

class TriangleTypeIdentifier
{
    static void Main()
    {
        Console.WriteLine("Enter the lengths of the three sides of the triangle:");

        Console.Write("Side 1: ");
        int side1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Side 2: ");
        int side2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Side 3: ");
        int side3 = Convert.ToInt32(Console.ReadLine());

        if (side1 <= 0 || side2 <= 0 || side3 <= 0)
        {
            Console.WriteLine("Invalid side lengths. All sides must be positive numbers.");
        }
        else if (side1 == side2 && side2 == side3)
        {
            Console.WriteLine("Triangle Type: Equilateral");
        }
        else if (side1 == side2 || side2 == side3 || side1 == side3)
        {
            Console.WriteLine("Triangle Type: Isosceles");
        }
        else
        {
            Console.WriteLine("Triangle Type: Scalene");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}

