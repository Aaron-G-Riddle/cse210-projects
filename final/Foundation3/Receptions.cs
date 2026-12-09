class Receptions : Event
{
    private bool _rsvp;
    public Receptions(string title, string description, string date, double time, string address, bool rsvp)
    : base(title, description, date, time, address)
    {
        _rsvp = rsvp;
    }
}