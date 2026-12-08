using System;
using System.Collections.Generic; 


public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    //Abstract Method to be implemented by each derived class
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public abstract string GetDetailsString();

    public abstract string GetStringRepresentation();

    // Convert text to Base64 to protect the save-file format
    protected string Encode(string value)
    {
        return Convert.ToBase64String(
            System.Text.Encoding.UTF8.GetBytes(value));
    }

    protected static string Decode(string value)
    {
        return System.Text.Encoding.UTF8.GetString(
            Convert.FromBase64String(value));
    }


}
