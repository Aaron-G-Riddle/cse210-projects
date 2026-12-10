using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> _activities = new List<Activity>();
        Running run1 = new Running("Running", new DateOnly(2026, 03, 18), 30, 5);
        Bikes bike1 = new Bikes("Cycling", new DateOnly(2026, 03, 20), 90, 15);
        Swimming swim1 = new Swimming("Swimming", new DateOnly(2026, 03, 21), 45, 40);

        _activities.Add(run1);
        _activities.Add(bike1);
        _activities.Add(swim1);

        foreach(Activity activity in _activities)
        {
            Console.WriteLine(activity.GetSummary(activity.GetDistance(), activity.GetSpeed(), activity.GetPace()));
        }
    }
}