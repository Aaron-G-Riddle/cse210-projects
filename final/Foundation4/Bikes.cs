class Bikes : Activity
{
    private int _speed;
    public Bikes(string type, DateOnly date, int length, string activity, int speed)
    : base(type, date, length, activity)
    {
        _speed = speed;
    }
}