class Swimming : Activity
{
    private int _laps;
    public Swimming(string type, DateOnly date, int length, int laps)
    : base(type, date, length)
    {
        _laps = laps;
    }
    public override double GetDistance()
    {
        return _laps * 50.0 / 1000.0 * 0.62;
    }
    public override double GetSpeed()
    {
        return GetDistance() / base.GetLength() * 60;
    }
    public override double GetPace()
    {
        return base.GetLength() / GetDistance();
    }
}