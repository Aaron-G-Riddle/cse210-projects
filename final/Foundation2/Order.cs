using System.Reflection.Emit;

class Order
{
    private List<Product> _products = new List<Product>();
    private Customer _customer;
    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }
    public double GetTotalCost()
    {
        double total = 0;

        foreach(Product product in _products)
        {
            total += product.GetCost();
        }

        total += GetShippingCost();

        return total;
    }
    public string GetPackingLabel()
    {
        string pack_label = "";
        foreach (Product product in _products)
        {
            pack_label += $"Product: {product.GetProductName()} - ID: {product.GetProductID()}\n";
        }
        return $"""
        Packing Label
        {pack_label}
        """;
    }
    public string GetShippingLabel()
    {
        return $"""
        Shipping Label
        Name: {_customer.GetName()} - Address: {_customer.GetAddress()}
        """;
    }
    public int GetShippingCost()
    {
        if (_customer.IsInUSA())
        {
            return 5;
        }
        else
        {
            return 35;
        }
    }
}