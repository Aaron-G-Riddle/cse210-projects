using System;

class Program
{
    static void Main(string[] args)
    {
        // Base Event
        Address address1 = new Address("123 Main St", "Rigby", "ID", "USA");

        Event event1 = new Event("Party", "Time to party!", new DateTime(2025, 12, 19), new TimeSpan(10, 0, 0), address1);
        Console.WriteLine(event1.GetStandard());
        Console.WriteLine();
        Console.WriteLine(event1.GetFull());
        Console.WriteLine();
        Console.WriteLine(event1.GetShort());
        Console.WriteLine("-------------------------------------");

        Address address2 = new Address("2240 Buena Creek Rd", "Vista", "CA", "USA");

        Receptions event2 = new Receptions("David and Acasia's Wedding", "Come celebrate the new couple!", new DateTime(2027, 03, 04), new TimeSpan(5, 30, 0), address2, "rsvp@gmail.com");
        Console.WriteLine(event2.GetStandard());
        Console.WriteLine();
        Console.WriteLine(event2.GetFull());
        Console.WriteLine(event2.GetShort());
        Console.WriteLine("-------------------------------------");

        Address address3 = new Address("932 Random Rd", "Kansas City", "Michigan", "USA");

        Lectures event3 = new Lectures("The Escense of Life", "Learn what life means to you, right now.", new DateTime(2027, 01, 01), new TimeSpan(9, 0, 0), address3, "Kyle Johnson", 400);
        Console.WriteLine(event3.GetStandard());
        Console.WriteLine();
        Console.WriteLine(event3.GetFull());
        Console.WriteLine(event3.GetShort());
        Console.WriteLine("-------------------------------------");

        Address address4 = new Address("345 Quick St", "Tampa", "Florida", "USA");

        Outdoor event4 = new Outdoor("Friend Get Together", "Catching up and remembering the good old days.", new DateTime(2027, 09, 23), new TimeSpan(3, 15, 0), address4, "Partly cloudy with sunny skies.");
        Console.WriteLine(event4.GetStandard());
        Console.WriteLine();
        Console.WriteLine(event4.GetFull());
        Console.WriteLine(event4.GetShort());
    }
}