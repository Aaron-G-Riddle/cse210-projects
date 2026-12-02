class ListingActivity : BaseActivity
{
    private Random rnd = new Random();
    private List<string> prompts = ["Who are people that you appreciate?",
"What are personal strengths of yours?",
"Who are people that you have helped this week?",
"When have you felt the Holy Ghost this month?",
"Who are some of your personal heroes?"];
    public ListingActivity(): base("Listing", "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.")
    {
    }
    public void RunActivity()
    {
        StartActivity();
        RunCountDownMessage("Get Ready", 5);
        int prompt = rnd.Next(1,6);
        RunSpinner(prompts[prompt], 10);
        int responses = 0;
        StartTimer();
        while (! HasTimerExpired())
        {
            Console.ReadLine();
            responses++;
        }
        RunSpinner($"You entered {responses} responses!", 5);
        EndActivity();
    }
}