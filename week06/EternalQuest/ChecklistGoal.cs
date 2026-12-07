
using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus) : base(name, description, points)
    {
        _target = target;
        _amountCompleted = 0;
        _bonus = bonus;
    }

    public override void RecordEvent()
    {
        _amountCompleted++;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        return $"Target: {_target}, Bonus: {_bonus}";
    }
    public override string GetStringRepresentation()
    {
        return $"[{(IsComplete() ? " " : "X")}]{GetName()} ({GetDescription()}) - {GetPoints()} points - Completed {_amountCompleted}/{_target} times";
    }
}