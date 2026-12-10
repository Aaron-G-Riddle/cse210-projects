class Outdoor : Event
{
    private string _weather;
    public Outdoor(string title, string description, DateTime date, TimeSpan time, Address address, string weather)
    : base(title, description, date, time, address)
    {
        _weather = weather;
    }
    public override string GetFull()
    {
        return $"""
        Event Type: Outdoor Gathering
        {base.GetFull()}
        Weather Conditions: {_weather}
        
        """;
    }
    public override string GetShort()
    {
        return $"""
        Event Type: Outdoor Gathering
        {base.GetShort()}
        """;
    }
}