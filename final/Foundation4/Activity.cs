using System.Runtime.InteropServices;

abstract class Activity
{
    private string _type;
    private DateOnly _date;
    private int _length;
    public Activity(string type, DateOnly date, int length)
    {
        _type = type;
        _date = date;
        _length = length;
    }
    public double GetLength()
    {
        return _length;
    }
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public string GetSummary(double distance, double speed, double pace)
    {
        return $"{_date:dd MMM yyyy} {_type} ({_length} min) - Distance {distance:F2} miles, Speed {speed:F2} mph, Pace: {pace:F2} min per mile";
    }
}