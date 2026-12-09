class Swimming : Activity
{
    private int _laps;
    public Swimming(string type, DateOnly date, int length, string activity, int laps)
    : base(type, date, length, activity)
    {
        _laps = laps;
    }
}