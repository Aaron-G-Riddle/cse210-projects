class Receptions : Event
{
    private string _email;
    public Receptions(string title, string description, DateTime date, TimeSpan time, Address address, string email)
    : base(title, description, date, time, address)
    {
        _email = email;
    }
    public override string GetFull()
    {
        return $"""
        Event Type: Reception
        {base.GetFull()}
        RSVP Email: {_email}
        
        """;
    }
    public override string GetShort()
    {
        return $"""
        Event Type: Reception
        {base.GetShort()}
        """;
    }
}