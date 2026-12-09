class Address
{
    private string _address;
    private string _city;
    private string _stateProv;
    private string _country;
    public Address(string address, string city, string stateProv, string country)
    {
        _address = address;
        _city = city;
        _stateProv = stateProv;
        _country = country;
    }
    public bool InUSA()
    {
        if (_country == "USA")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public string GetFullAddress()
    {
        return $"""
        {_address}
        {_city}, {_stateProv}
        {_country}
        """;
    }
}