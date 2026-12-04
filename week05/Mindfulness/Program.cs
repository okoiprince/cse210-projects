using System;

class Program
{
    static void Main(string[] args)
    {
       int choice = 0;

        while (choice != 5)
        {
            Console.Clear();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start gratitude activity");
            Console.WriteLine("  5. Quit");
            Console.Write("Select a choice from the menu: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid choice. Please try again.");
                Console.ReadKey();
                continue;
            }

            Console.Clear();

            //Switch choice base on user selection
            switch (choice)
            {
                //Breathing Activity
                case 1:
                    BreathingActivity breathing = new BreathingActivity();
                    breathing.Run();
                    break;

                //Reflecting Activity
                case 2:
                    ReflectingActivity reflecting = new ReflectingActivity();
                    reflecting.Run();
                    break;

                //Listing Activity
                case 3:
                    ListingActivity listing = new ListingActivity();
                    listing.Run();
                    break;

                //Exceed Requirements, Added Another kind of Activity, Things to be grateful for.

                case 4:
                    GratitudeActivity gratitude = new GratitudeActivity();
                    gratitude.Run();
                    break;

                //Quit
                case 5:
                    Console.WriteLine("Thank you for using the Mindfulness Program!");
                    break;

                //Wrong Choice
                default:
                    Console.WriteLine("Invalid choice. Please select 1, 2, 3, 4 or 5.");
                    break;
            }

            if (choice >= 1 && choice <= 4)
            {
                Console.WriteLine();
                Console.WriteLine("Press Enter to return to the menu.");
                Console.ReadLine();
            }
        }
    }
}