using System;
using System.Globalization;
using System.Runtime.InteropServices;

public abstract class Activity
{
    private DateTime _date;
    private int _length;

    public Activity (DateTime date, int length)
    {
        _date = date;
        _length = length;
    }

    public DateTime GetDate()
    {
        return _date;
    }

    public int GetLength()
    {
        return _length;
    }

    //Abstract Method to be Overriden
    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public abstract string GetActivityType();

    //Get the summary record
    public string GetSummary()
    {
        return $"{_date.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)} " +
        $"{GetActivityType()} ({_length} min): " +
        $"Distance: {GetDistance():0.0} km, " +
        $"Speed: {GetSpeed():0.0} kph, " +
        $"Pace: {GetPace():0.##} min per km";
    }
}