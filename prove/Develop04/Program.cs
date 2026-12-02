using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        int choice = 0;
        Menu menu = new Menu();
        while (choice != 4)
        {
            choice = menu.DisplayMenu();
            if (choice == 1)
            {
                Console.Clear();
                BreathingActivity breathingActivity = new BreathingActivity();
                breathingActivity.RunActivity();
            }
            else if (choice == 2)
            {
                Console.Clear();
                ReflectionActivity reflectionActivity = new ReflectionActivity();
                reflectionActivity.RunActivity();
            } 
            else if (choice == 3)
            {
                Console.Clear();
                ListingActivity listingActivity = new ListingActivity();
                listingActivity.RunActivity();
            }
        }
    }
}