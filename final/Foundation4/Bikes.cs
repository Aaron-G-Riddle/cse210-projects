class Bikes : Activity
{
    private int _speed;
    public Bikes(string type, DateOnly date, int length, int speed)
    : base(type, date, length)
    {
        _speed = speed;
    }
    public override double GetDistance()
    {
        return _speed * base.GetLength() / 60;
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        return base.GetLength() / GetDistance();
    }
}