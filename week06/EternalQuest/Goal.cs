
using System;

public class Goal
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
    public string GetName()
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

    public virtual void RecordEvent()
    {
    }

    public virtual bool IsComplete()
    {
        return false;
    }

    public virtual string GetDatailsString()
    {
        return _shortName;
    }
    public virtual string GetStringRepresentation()
    {
        return _shortName;
    }
}
