using System.Runtime.InteropServices;

class Event
{
    private string _title;
    private string _description;
    private DateTime _date; // Find the correct way to do this
    private TimeSpan _time; // Find the correct way to do this
    private Address _address;

    public Event(string title, string description, DateTime date, TimeSpan time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }

    public string GetStandard()
    {
        return $"""
        Event: {_title}
        {_description}
        Date: {_date:MMMM d, yyyy}
        Time: {_time:hh\:mm}
        {_address.GetFullAddress()}
        """;
    }
    public virtual string GetFull() // This may need to be abstract or virtual so the children classes can override and display the additional info
    {
        return GetStandard();
    }
    public virtual string GetShort() // This one too
    {
        return $"""
        Event: {_title}
        Date: {_date:MMMM d, yyyy}

        """;
    }
}