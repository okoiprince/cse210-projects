using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity(): base("Breathing Activity", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
        
    }

    //Perform Activity
    public void Run()
    {
         DisplayStartingMessage();

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            double remaining = GetDuration() - timer.Elapsed.TotalSeconds;

            int seconds = (int)Math.Ceiling(Math.Min(4, remaining));

            Console.WriteLine("Breathe in...");
            ShowCountDown(seconds);

            if (timer.Elapsed.TotalSeconds >= GetDuration())
            {
                break;
            }

            remaining = GetDuration() - timer.Elapsed.TotalSeconds;

            seconds = (int)Math.Ceiling(Math.Min(4, remaining));

            Console.WriteLine("Breathe out...");
            ShowCountDown(seconds);
        }

        timer.Stop();

        DisplayEndingMessage();
    }
}