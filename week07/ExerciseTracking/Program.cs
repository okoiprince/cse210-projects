using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create a running activity
        Running running = new Running(new DateTime(2026, 11, 3), 30, 5.0);

        // Create a cycling activity
        Cycling cycling = new Cycling(new DateTime(2026, 11, 4), 45, 20.0);

        // Create a swimming activity
        Swimming swimming = new Swimming(new DateTime(2026, 11, 5), 40, 30);

        // Store all activities in the same list
        List<Activity> activities = new List<Activity>();

        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display the summaries
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }


        /*This Program demonstrates the use of the four OOP Concepts such as Abstraction, Encapsulation, Inheritance and Polymorphism */ 

    }
}