using System.Runtime.CompilerServices;

class BaseActivity
{
    private int _duration;
    private DateTime _endTime;
    private string _activityName;
    private string _description;

    public BaseActivity()
    {
    }
    public BaseActivity(string name, string description)
    {
        _activityName = name;
        _description = description;
    }
    public void StartActivity()
    {
        Console.WriteLine($"""
        Welcome to the {_activityName} activity!
        {_description}
        How long would you like to do this activty? - 
        """);
        ObtainDuration();
    }
    public void StartTimer()
    {
        _endTime = DateTime.Now.AddSeconds(_duration);
    }
    public bool HasTimerExpired()
    {
        return DateTime.Now > _endTime;
    }
    public void RunCountDownMessage(string message, int seconds)
    {
        Console.CursorVisible = false;
        for (int i = seconds; i>0; i--)
        {
            Console.Clear();
            Console.WriteLine($"{message} - {i}");
            Thread.Sleep(1000);
        }
        Console.CursorVisible = true;
    }
    public void RunSpinner(string message, int seconds)
    {
        Console.CursorVisible = false;
        // DateTime now = DateTime.Now;
        DateTime endTime = DateTime.Now.AddSeconds(seconds);
        // for (int i = 0; i < seconds; i++)
        Console.WriteLine($"{message}");
        while (DateTime.Now < endTime)
        {
            Console.Write("+");
            Thread.Sleep(200);
            Console.Write("\b");
            Console.Write("/");
            Thread.Sleep(200);
            Console.Write("\b");
            Console.Write("-");
            Thread.Sleep(200);
            Console.Write("\b");
            Console.Write("~");
            Thread.Sleep(200);
            Console.Write("\b");
        }
        Console.CursorVisible = true;        
    }
    public void EndActivity()
    {
        Console.Clear();
        RunSpinner("Well Done!", 3);
        Console.Clear();
        RunSpinner($"You have just completed the {_activityName} activity for {_duration} seconds.", 7);
        Console.Clear();
        RunSpinner("Returning to Menu ", 5);
        Console.Clear();
    }
    private void ObtainDuration()
    {
        string input = Console.ReadLine();
        int duration = int.Parse(input);
        _duration = duration;
    }
}