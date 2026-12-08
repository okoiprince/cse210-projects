using System;
using System.Globalization;
using System.Runtime.InteropServices;

public abstract class Activity
{
    private DateTime _date;
    private int _length;

    //Parent or Base Constructor for the parent class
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

    //Create Virtual Method to be Overridden in Derived Classes
    public virtual double GetDistance()
    {
        return 0;
    }

    public virtual double GetSpeed()
    {
        return 0;
    }

    public virtual double GetPace()
    {
        return 0;
    }

    public abstract string GetActivityType();

    //Get the summary record
    public string GetSummary()
    {
        return $"{_date.ToString("dd MMM yyyy")} " +
            $"{GetActivityType()} ({_length} min): " +
            $"Distance: {GetDistance():0.0} km, " +
            $"Speed: {GetSpeed():0.0} kph, " +
            $"Pace: {GetPace():0.##} min per km";
    }
}