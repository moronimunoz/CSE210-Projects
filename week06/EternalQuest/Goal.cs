using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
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

    // Puntos extra que se ganan al completar la meta (solo ChecklistGoal tiene bonus).
    public virtual int GetBonus()
    {
        return 0;
    }

    public abstract void RecordEvent();

    public abstract bool IsComplete();

    // Texto que se muestra al listar: "[X] Nombre (Descripcion)"
    public virtual string GetDetailsString()
    {
        string box = IsComplete() ? "X" : " ";
        return $"[{box}] {_shortName} ({_description})";
    }

    // Texto que se guarda en el archivo.
    public abstract string GetStringRepresentation();
}