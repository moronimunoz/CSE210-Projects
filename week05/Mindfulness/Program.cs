using System;
using System.Threading;
using System.Collections.Generic;

/*I added an extra feature to exceed the core requirements:
a dictionary that stores how many times the user completes
each activity and displays a summary of their activity
statistics when they exit the program.*/

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, int> activityCounts = new Dictionary<string, int>
        {
            { "1", 0 },
            { "2", 0 },
            { "3", 0 }
        };

        string choice = "";

        while (choice != "4")
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Breathing Activity");
            Console.WriteLine("  2. Reflection Activity");
            Console.WriteLine("  3. Listing Activity");
            Console.WriteLine("  4. Quit");
            Console.WriteLine();

            Console.Write("Select a choice from the menu: ");

            choice = Console.ReadLine();

            if (choice == "1")
            {
                BreathingActivity breathing = new BreathingActivity();
                breathing.Run();
                int newCount = activityCounts[choice];
                activityCounts[choice] = newCount + 1;
            }
            else if (choice == "2")
            {
                ReflectingActivity reflecting = new ReflectingActivity();
                reflecting.Run();
                int newCount = activityCounts[choice];
                activityCounts[choice] = newCount + 1;
            }
            else if (choice == "3")
            {
                ListingActivity listing = new ListingActivity();
                listing.Run();
                int newCount = activityCounts[choice];
                activityCounts[choice] = newCount + 1;
            }
            else if (choice == "4")
            {
                Console.WriteLine($"Activity Summary:");
                Console.WriteLine();
                Console.WriteLine($"Breathing Activity: {activityCounts["1"]}");
                Console.WriteLine($"Reflection Activity: {activityCounts["2"]}");
                Console.WriteLine($"Listing Activity: {activityCounts["3"]}");
                Console.WriteLine();
                Console.WriteLine("Total activities completed: " + (activityCounts["1"] + activityCounts["2"] + activityCounts["3"]));
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
                Thread.Sleep(1500);
            }
        }
    }
}
