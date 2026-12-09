class Running : Activity
{
    private int _distance;
    public Running(string type, DateOnly date, int length, string activity, int distance)
    : base(type, date, length, activity)
    {
        _distance = distance;
    }
}