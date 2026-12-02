class BreathingActivity : BaseActivity
{

    public BreathingActivity(): base("Breathing", "This acitivity will help you do mindful breathing.")
    {
    }
    public void RunActivity()
    {
        // call StartActivity() method
        StartActivity();
        RunCountDownMessage("Get Ready", 5);
        StartTimer();
        while (! HasTimerExpired())
        {
            RunCountDownMessage("Breathe in ...", 4);
            RunCountDownMessage("Breathe out...", 6);
        }

        EndActivity();
    }
}