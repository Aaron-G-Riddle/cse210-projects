class ChecklistGoal : BaseGoal
{
    private int _numberOfCompletions;
    private int _maxGoals;
    private int _bonusPoints;
    public ChecklistGoal(string name, string description, int points, string goalType, bool status, int completions, int max, int bonus)
    : base (name, description, points, complete, goalType)
    {
    }

    public ChecklistGoal() : base("ChecklistGoal")
    {
    }

    public override int RecordEvent()
    {
        // TODO
    }
    public override string GetConsoleString()
    {
        // TODO
    }
    public override string GetFileSystemString()
    {
        // TODO
    }
    private void ObtainMaxGoal()
    {
        
    }
    private void ObtainBonusPoints()
    {
        
    }
}