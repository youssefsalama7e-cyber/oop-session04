public struct DeliveryAddress
{
    public string Street { get; set; }
    public string City { get; set; }

    public DeliveryAddress(string street, string city)
    {
        Street = street;
        City = city;
    }

    public string GetFullAddress()
    {
        return $"{Street}, {City}";
    }
} 

