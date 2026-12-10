using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("123 Main St.", "Rigby", "ID", "USA");
        Address address2 = new Address("980 W Worm Rd.", "Edmonton", "AB", "Canada");

        Customer customer1 = new Customer("Aaron Riddle", address1);
        Customer customer2 = new Customer("John Doe", address2);

        Product pro1 = new Product("Basketball", 1, 15, 3);
        Product pro2 = new Product("Toothbrush", 32, 2, 20);
        Product pro3 = new Product("Desk", 23, 150, 1);
        Product pro4 = new Product("Laptop", 121, 800, 1);
        Product pro5 = new Product("Chair", 945, 40, 4);
        Product pro6 = new Product("Running Shoes", 423, 60, 2);

        Order order1 = new Order([pro1, pro2, pro3], customer1);
        Order order2 = new Order([pro4, pro5, pro6], customer2);

        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine($"Total: ${order1.GetTotalCost()}");
        Console.WriteLine();

        Console.WriteLine("--------------------------------------------------");

        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine($"Total: ${order2.GetTotalCost()}");
    }
}