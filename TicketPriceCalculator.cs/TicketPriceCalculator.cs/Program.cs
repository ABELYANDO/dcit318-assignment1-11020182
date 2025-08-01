// See https://aka.ms/new-console-template for more information
using System;

class TicketPriceCalculator
{
    static void Main()
    {
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        double ticketPrice;

        if (age <= 12 || age >= 65)
        {
            ticketPrice = 7.0; // Discounted price
        }
        else
        {
            ticketPrice = 10.0; // Regular price
        }

        Console.WriteLine("Ticket Price: GHC" + ticketPrice);
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}

