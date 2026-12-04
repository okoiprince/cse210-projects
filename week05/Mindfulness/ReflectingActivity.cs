using System;
using System.Diagnostics;

public class ReflectingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private Random _random;

    public ReflectingActivity()
        : base(
            "Reflecting Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life."
        )
    {

        _random = new Random();

        _prompts = new List<string>
        {
            "Think of a time when you stood up for someone else.",
            "Think of a time when you did something really difficult.",
            "Think of a time when you helped someone in need.",
            "Think of a time when you did something truly selfless."
        };

        _questions = new List<string>
        {
            "Why was this experience meaningful to you?",
            "Have you ever done anything like this before?",
            "How did you get started?",
            "How did you feel when it was done?",
            "What made this time different than other times when you were not as successful?",
            "What is your favorite thing about this experience?",
            "What could you learn from this experience that applies to other situations?",
            "What did you learn about yourself through this experience?",
            "How can you keep this experience in mind in the future?"
        };
    }

    // Run activity
    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("Consider the following prompt:");

        DisplayPrompt();

        Console.WriteLine();
        Console.WriteLine("When you have something in mind, press Enter to continue.");

        Console.ReadLine();

        Console.WriteLine("Now ponder on each of the following questions as they relate to this experience.");

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            DisplayQuestion();

            double remaining = GetDuration() - timer.Elapsed.TotalSeconds;

            int seconds = (int)Math.Ceiling(Math.Min(5, remaining));

            if (seconds > 0)
            {
                ShowSpinner(seconds);
            }
        }

        timer.Stop();

        DisplayEndingMessage();
    }

    // Get random prompt
    public string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);

        return _prompts[index];
    }

    // Get random question
    public string GetRandomQuestion()
    {
        int index = _random.Next(_questions.Count);

        return _questions[index];
    }

    // Display prompt
    public void DisplayPrompt()
    {
        Console.WriteLine();
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
    }

    // Display question
    public void DisplayQuestion()
    {
        Console.WriteLine();
        Console.WriteLine($"> {GetRandomQuestion()}");
    }
}