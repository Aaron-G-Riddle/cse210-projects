class Running : Activity
{
    private int _distance;
    public Running(string type, DateOnly date, int length, int distance)
    : base(type, date, length)
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        return _distance / base.GetLength() * 60;
    }
    public override double GetPace()
    {
        return base.GetLength() / _distance;
    }
}