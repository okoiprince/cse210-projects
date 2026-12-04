using System;
using System.Diagnostics;

public class GratitudeActivity : Activity
{
    private List<string> _questions;
    private List<string> _responses;
    private Random _random;


    //Gratitude Constructor 
    public GratitudeActivity()
        : base(
            "Gratitude Activity",
            "This activity will help you recognize the good things in your life. Take some time to appreciate the people, experiences and opportunities that bring happiness and meaning to your life."
        )
    {
        _random = new Random();

        _responses = new List<string>();

        //Things to be grateful for
        _questions = new List<string>
        {
            "What is one thing that made you smile today?",
            "Who has positively influenced your life?",
            "What opportunity are you grateful for?",
            "What is something about yourself that you appreciate?",
            "What is one challenge that has helped you grow?",
            "What simple pleasure do you enjoy every day?",
            "What is one thing your family has done for you?",
            "What is something beautiful you have experienced recently?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine("Take a moment to think about the blessings in your life.");
        Console.WriteLine();

        Stopwatch timer = Stopwatch.StartNew();

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            int index = _random.Next(_questions.Count);

            Console.WriteLine(_questions[index]);
            Console.Write("Your response: ");

            string response = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(response))
            {
                _responses.Add(response);
            }
        }

        timer.Stop();

        Console.WriteLine();
        Console.WriteLine($"You identified {_responses.Count} things to be grateful for!");

        DisplayEndingMessage();
    }
}