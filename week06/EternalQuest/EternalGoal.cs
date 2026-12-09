using System;

public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    // Se puede registrar infinitas veces; los puntos los suma el GoalManager.
    public override void RecordEvent()
    {
    }

    // Una meta eterna nunca se completa.
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{GetName()},{GetDescription()},{GetPoints()}";
    }
}