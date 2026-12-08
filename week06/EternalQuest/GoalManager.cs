using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private int _streakDays = 0;
    private DateTime _lastRecordedDate = DateTime.MinValue;
    private List<string> _badges = new List<string>();

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            DisplayPlayerInfo();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": 
                    CreateGoal(); 
                    break;

                case "2": 
                    ListGoalDetails(); 
                    break;
                case "3": 
                    SaveGoals(); 
                    break;

                case "4": 
                    LoadGoals(); 
                    break;

                case "5": 
                    RecordEvent(); 
                    break;

                case "6": 
                    Console.WriteLine("Keep striving on your Eternal Quest! Goodbye."); 
                    break;

                default: 
                    Console.WriteLine("Invalid option. Please try again.\n"); 
                    break;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        int level = (_score / 1000) + 1;
        string title = level switch
        {
            1 => "Novice Seeker",
            2 => "Diligent Disciple",
            3 => "Steadfast Pilgrim",
            4 => "Covenant Keeper",
            _ => "Master of the Eternal Quest"
        };

        Console.WriteLine($"You have {_score} points. | Level {level}: {title}\n");
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        Console.WriteLine();
    }

    private void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
        Console.WriteLine();
    }

    private void RecordEvent()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        Console.Write("Which goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index >= 0 && index < _goals.Count)
        {
            int oldLevel = (_score / 1000) + 1;
            int pointsEarned = _goals[index].RecordEvent();
            _score += pointsEarned;
            int newLevel = (_score / 1000) + 1;

            Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");
            Console.WriteLine($"You now have {_score} points.");

            if (newLevel > oldLevel)
            {
                Console.WriteLine($"*** LEVEL UP! You reached Level {newLevel}! ***");
            }
            Console.WriteLine();
        }
    }

    private void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved successfully!\n");
    }

    private void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.\n");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(':');
            string goalType = parts[0];
            string[] data = parts[1].Split(',');

            if (goalType == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(data[0], data[1], int.Parse(data[2])));
            }
            else if (goalType == "EternalGoal")
            {
                _goals.Add(new EternalGoal(data[0], data[1], int.Parse(data[2])));
            }
            else if (goalType == "ChecklistGoal")
            {
                _goals.Add(new ChecklistGoal(data[0], data[1], int.Parse(data[2]), int.Parse(data[3]), int.Parse(data[4])));
            }
        }
        Console.WriteLine("Goals loaded successfully!\n");
    }

    private void CheckAndAwardBadges(Goal recordedGoal)
    {
        if (!_badges.Contains("First Step") && _score > 0)
            _badges.Add("First Step");

        if (!_badges.Contains("Thousand Club") && _score >= 1000)
            _badges.Add("Thousand Club");

        if (!_badges.Contains("Finisher") && recordedGoal.IsComplete())
            _badges.Add("Finisher");

        if (!_badges.Contains("Iron Will") && _streakDays >= 3)
            _badges.Add("Iron Will (3-Day Streak)");
    }

    private int ApplyStreakBonus(int basePoints)
    {
        if (basePoints <= 0) return basePoints; // No bonus on negative goals

        DateTime today = DateTime.Today;
        if (_lastRecordedDate == today.AddDays(-1))
        {
            _streakDays++;
        }
        else if (_lastRecordedDate != today)
        {
            _streakDays = 1;
        }
        _lastRecordedDate = today;

        double multiplier = 1.0 + Math.Min(_streakDays * 0.10, 0.50);
        return (int)Math.Round(basePoints * multiplier);
    }
}