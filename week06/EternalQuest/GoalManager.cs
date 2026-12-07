
using System;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager(){}
    public void Start()
    {
        _goals = new List<Goal>();
        _score = 0;
    }
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"You have {_score} points.");
    }

    public void ListGoalsNames()
    {
        Console.WriteLine("The Goals are:");
        foreach (var goal in _goals)
        {
            Console.WriteLine($"- {goal.GetStringRepresentation()}");
        }
    }

    public void ListGoalsDetails()
    {
        Console.WriteLine("Goals:");
        foreach (var goal in _goals)
        {
            Console.WriteLine($"- {goal.GetDatailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goals");
        Console.WriteLine("  3. Checklist Goals");
        Console.WriteLine();

        Console.Write("Which type of goal would you like to create? ");
        string choice = Console.ReadLine();
        Console.Write("Enter the name of the goal: ");
        string name = Console.ReadLine();
        Console.Write("Enter the description of the goal: ");
        string description = Console.ReadLine();
        Console.Write("Enter the points for the goal: ");
        int points = int.Parse(Console.ReadLine());

        if (choice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (choice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (choice == "3")
        {
            Console.Write("Enter the target number of completions for the checklist goal: ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("Enter the bonus points for completing the checklist goal: ");
            int bonus = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (choice != "1" && choice != "2" && choice != "3")
        {
            Console.WriteLine("Not a valid option. Please choose option 1, 2, or 3.");
        }
    }

    public void RecordEvent()
    {
        // Implementation for recording an event
    }

    public void SaveGoals()
    {
        // Implementation for saving goals
    }

    public void LoadGoals()
    {
        // Implementation for loading goals
    }
}