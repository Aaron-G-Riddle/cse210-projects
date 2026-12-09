class Event
{
    private string _title;
    private string _description;
    private string _date; // Find the correct way to do this
    private double _time; // Find the correct way to do this
    private string _address;

    public Event(string title, string description, string date, double time, string address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public void DisplayStandard()
    {
        Console.WriteLine($"""
        Event: {_title}
        {_description}
        Date: {_date}
        Time: {_time}
        {_address}
        """);
    }
    public void DisplayFull() // This may need to be abstract or virtual so the children classes can override and display the additional info
    {
        
    }
    public void DisplayShort() // This one too
    {
        
    }
}