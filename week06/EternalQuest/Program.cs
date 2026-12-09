using System;

/*
 * Eternal Quest - Goal Tracker
 *
 * HOW I EXCEEDED THE REQUIREMENTS (creativity):
 *  1. Level system: the player gains a level every 500 points. A
 *     "Level up!" message appears when a new level is reached, and the
 *     current level is shown next to the score (see GoalManager.GetLevel).
 *  2. Negative goals: a new kind of goal (NegativeGoal class) for bad habits.
 *     Each time it is recorded the player LOSES points instead of gaining them.
 *  3. Celebration messages: the program congratulates the player when
 *     earning points, announces the bonus when a checklist goal is completed,
 *     and encourages the player when points are lost.
 *  4. Input validation: numbers are validated, invalid menu options are
 *     handled, and loading a file with bad lines does not crash the program.
 */
class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}