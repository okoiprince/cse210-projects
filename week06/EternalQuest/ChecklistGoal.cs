using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    public ChecklistGoal(string shortName, string description, int points, int target, int bonus) : base(shortName, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (_amountCompleted >= _target)
        {
            Console.WriteLine("You have completed this checklist goal!");
            return 0;
        }

        _amountCompleted++;

        Console.WriteLine(
            $"Progress: {_amountCompleted}/{_target}");

        int earnedPoints = GetPoints();

        // Award the bonus only when the target is reached.
        if (_amountCompleted == _target)
        {
            earnedPoints += _bonus;

            Console.WriteLine("\n");
            Console.WriteLine("CONGRATULATIONS!");
            Console.WriteLine("Done, You completed your checklist goal!");
            Console.WriteLine($"Bonus awarded: {_bonus} points");
            Console.WriteLine(" ");
        }

        return earnedPoints;

    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";

        int percentage = (int)(
            (double)_amountCompleted / _target * 100);

        return $"{status} {GetShortName()} ({GetDescription()})\n" +
               $"    Completed {_amountCompleted}/{_target} times\n" +
               $"    Progress: {new string('#', percentage / 10)}" +
               $"{new string('-', 10 - percentage / 10)} {percentage}%";
    }

    public override string GetStringRepresentation()
    {
        return $"Checklist|{Encode(GetShortName())}|" +
        $"{Encode(GetDescription())}|{GetPoints()}|" +
        $"{_amountCompleted}|{_target}|{_bonus}";
    }
}