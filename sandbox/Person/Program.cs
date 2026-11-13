using System.Security.Cryptography;

class Program
{
    public static void DisplayPersonInformation(Person person)
    {
        // if (person is Doctor d)
        // {
        //     Console.WriteLine(d.GetDoctorInformation());
        // }
        // else if (person is Police p)
        // {
        //     Console.WriteLine(p.GetPoliceInformation());
        // }
        // else
        // {
        Console.Write($"Salary: {person.GetSalary()} ");
        Console.WriteLine(person.GetPersonInformation());
        // }
    }

    public static void Main()
    {
        // Person person = new Person("Aaron", "Riddle", 25, 175);
        // Console.WriteLine(person.GetPersonInformation());

        Doctor myDoctor = new Doctor("Bob", "Payne", 45, 279, "Knife");
        Console.WriteLine(myDoctor.GetPersonInformation());

        Police myPolice = new Police("Doug", "Phillips", 31, 186, "Taser");
        Console.WriteLine(myPolice.GetPersonInformation());

        List<Person> myPeople = new List<Person>();

        // myPeople.Add(person);

        myPeople.Add(myDoctor);

        myPeople.Add(myPolice);
    }
}
