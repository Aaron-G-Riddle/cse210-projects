class Order
{
    List<Product> _products = new List<Product>();
    List<Customer> _customers = new List<Customer>();
    public int GetTotalCost()
    {
        
    }
    public string GetPackingLabel()
    {
        
    }
    public string GetShippingLabel()
    {
        
    }
    public int GetShippingCost()
    {
        Address address = new Address("", "", "", "");
        address.InUSA();
        if (true)
        {
            return 5;
        }
        else
        {
            return 35;
        }
    }
}