using System.Runtime.InteropServices;

class Lectures : Event
{
    private string _speaker;
    private int _capacity;
    public Lectures(string title, string description, string date, double time, string address, string speaker, int capacity) 
    : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }
}