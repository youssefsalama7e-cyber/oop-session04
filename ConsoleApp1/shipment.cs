public abstract class Shipment
{
    private string _trackingCode;
    private string _description;
    private decimal _weight;
    private decimal _deliveryFee;

    public string TrackingCode
    {
        get { return _trackingCode; }
        private set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _trackingCode = value;
        }
    }

    public string Description
    {
        get { return _description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _description = value;
        }
    }

    public decimal Weight
    {
        get { return _weight; }
        set
        {
            if (value > 0)
                _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return _deliveryFee; }
        private set
        {
            if (value > 0)
                _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public abstract decimal EstimatedCost { get; }
    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress())
    {
    }

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        _trackingCode = "N/A";
        _description = "Unknown";
        _weight = 1;
        _deliveryFee = 50;

        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight > 0)
            Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal packingWeight)
    {
        if (newWeight > 0 && packingWeight >= 0)
            Weight = newWeight + packingWeight;
    }

    public abstract void PrintShipment();
}
