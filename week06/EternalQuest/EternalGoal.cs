
using System;

public class EternalGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public EternalGoal(string name, string description, int points) : base(name, description, points)
    {
        _target = 0;
        _amountCompleted = 0;
        _bonus = 0;
    }

    public override void RecordEvent()
    {
        _amountCompleted++;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetStringRepresentation()
    {
        return $"[{(IsComplete() ? " " : "X")}] {GetName()} ({GetDescription()}) - {GetPoints()} points - Completed {_amountCompleted}/{_target} times";
    }
}