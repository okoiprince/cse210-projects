public class NegativeGoal : Goal
{
    private int _timesTriggered;

    public NegativeGoal(string shortName, string description, int points, int timesTriggered = 0) 
        : base(shortName, description, points)
    {
        _timesTriggered = timesTriggered;
    }

    public override int RecordEvent()
    {
        _timesTriggered++;
        // Returns a negative value to deduct from total score
        return -GetPoints(); 
    }

    public override bool IsComplete() => false;

    public override string GetDetailsString()
    {
        return $"[!] {GetShortName()} ({GetDescription()}) -- Penalty: -{GetPoints()} pts | Slipped up: {_timesTriggered} times";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetShortName()},{GetDescription()},{GetPoints()},{_timesTriggered}";
    }
}