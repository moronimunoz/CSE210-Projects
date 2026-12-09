using System;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice == "6")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Not a valid option. Please choose a number from 1 to 6.");
            }
        }
    }

    // Extra de creatividad: un nivel nuevo cada 500 puntos.
    private int GetLevel()
    {
        return Math.Max(1, (_score / 500) + 1);
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points. (Level {GetLevel()})");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");
        if (_goals.Count == 0)
        {
            Console.WriteLine("(no goals yet)");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit, loses points)");
        Console.Write("Which type of goal would you like to create? ");
        string choice = Console.ReadLine();

        if (choice != "1" && choice != "2" && choice != "3" && choice != "4")
        {
            Console.WriteLine("Not a valid option. Please choose option 1, 2, 3, or 4.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();
        int points = ReadInt("What is the amount of points associated with this goal? ");

        if (choice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (choice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (choice == "4")
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }
        else
        {
            int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create one first.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();
        int number = ReadInt("Which goal did you accomplish? ");

        if (number < 1 || number > _goals.Count)
        {
            Console.WriteLine("That goal number does not exist.");
            return;
        }

        Goal goal = _goals[number - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("That goal is already complete. No points awarded.");
            return;
        }

        goal.RecordEvent();

        int earned = goal.GetPoints();
        if (earned < 0)
        {
            Console.WriteLine($"Oh no! You lost {Math.Abs(earned)} points. Keep trying!");
        }
        else
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }

        // Si con este evento la meta quedo completa, se suma el bonus.
        if (goal.IsComplete() && goal.GetBonus() > 0)
        {
            earned += goal.GetBonus();
            Console.WriteLine($"Goal completed! Bonus of {goal.GetBonus()} points!");
        }

        int levelBefore = GetLevel();
        _score += earned;
        Console.WriteLine($"You now have {_score} points.");

        if (GetLevel() > levelBefore)
        {
            Console.WriteLine($"*** Level up! You are now level {GetLevel()}! ***");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("That file does not exist.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0 || !int.TryParse(lines[0], out int score))
        {
            Console.WriteLine("The file is empty or has an invalid format.");
            return;
        }

        List<Goal> loaded = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            Goal goal = ParseGoal(lines[i]);
            if (goal == null)
            {
                Console.WriteLine($"Could not read line {i + 1}, it was skipped.");
                continue;
            }
            loaded.Add(goal);
        }

        _score = score;
        _goals = loaded;
        Console.WriteLine("Goals loaded.");
    }

    // Convierte una linea del archivo en un objeto Goal. Devuelve null si el formato es invalido.
    private Goal ParseGoal(string line)
    {
        int colon = line.IndexOf(':');
        if (colon < 0)
        {
            return null;
        }

        string type = line.Substring(0, colon);
        string[] parts = line.Substring(colon + 1).Split(',');

        try
        {
            if (type == "SimpleGoal" && parts.Length == 4)
            {
                return new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3]));
            }
            else if (type == "EternalGoal" && parts.Length == 3)
            {
                return new EternalGoal(parts[0], parts[1], int.Parse(parts[2]));
            }
            else if (type == "NegativeGoal" && parts.Length == 3)
            {
                return new NegativeGoal(parts[0], parts[1], int.Parse(parts[2]));
            }
            else if (type == "ChecklistGoal" && parts.Length == 6)
            {
                // nombre, descripcion, puntos, bonus, target, completadas
                return new ChecklistGoal(parts[0], parts[1], int.Parse(parts[2]),
                    int.Parse(parts[4]), int.Parse(parts[3]), int.Parse(parts[5]));
            }
        }
        catch (FormatException)
        {
            return null;
        }

        return null;
    }

    // Pide un numero entero y repite hasta que el usuario escriba uno valido.
    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }
            Console.WriteLine("Please enter a valid whole number.");
        }
    }
}