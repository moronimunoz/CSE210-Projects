using System;

// Extra: "meta negativa" para malos habitos. Cada vez que se registra, se RESTAN puntos.
public class NegativeGoal : Goal
{
    public NegativeGoal(string name, string description, int points)
        : base(name, description, -Math.Abs(points))
    {
    }

    public override void RecordEvent()
    {
    }

    // Un mal habito no se "completa": es algo que se intenta evitar siempre.
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[-] {GetName()} ({GetDescription()}) -- Bad habit: loses {Math.Abs(GetPoints())} points each time";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetName()},{GetDescription()},{GetPoints()}";
    }
}