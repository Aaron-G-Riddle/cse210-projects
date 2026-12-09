class Activity
{
    private string _type;
    private DateOnly _date;
    private int _length;
    private List<string> _activities = new List<string>();
    public Activity(string type, DateOnly date, int length, string activity)
    {
        _type = type;
        _date = date;
        _length = length;
        _activities.Add(activity);
    }
}