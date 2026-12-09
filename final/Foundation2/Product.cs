using System.Diagnostics.Contracts;

class Product
{
    private string _name;
    private int _productID;
    private double _price;
    private int _quant;
    public Product(string name, int ID, double price, int quant)
    {
        _name = name;
        _productID = ID;
        _price = price;
        _quant = quant;
    }
    public double GetCost()
    {
        return _price * _quant;
    }
    public string GetProductName()
    {
        return _name;
    }
    public int GetProductID()
    {
        return _productID;
    }
}