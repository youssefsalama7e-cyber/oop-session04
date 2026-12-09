public class DeliveryCenter
{
    private Shipment[] _shipments;
    private string _centerName;

    public string CenterName
    {
        get { return _centerName; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                _centerName = value;
        }
    }

    public Driver Driver { get; set; }

    public DeliveryCenter(string centerName)
    {
        _centerName = "Main Center";
        CenterName = centerName;
        _shipments = new Shipment[20];
    }

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index < _shipments.Length)
                return _shipments[index];
            return null;
        }
        set
        {
            if (index >= 0 && index < _shipments.Length)
                _shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    return _shipments[i];
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] == null)
            {
                _shipments[i] = shipment;
                return true;
            }
        }
        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
            {
                _shipments[i] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("Delivery Center");
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] != null)
            {
                _shipments[i].PrintShipment();
            }
        }
    }

    public void PrintTrackingStatuses()
    {
        for (int i = 0; i < _shipments.Length; i++)
        {
            if (_shipments[i] is ITrackable trackableShipment)
            {
                Console.WriteLine(trackableShipment.GetTrackingStatus());
            }
        }
    }
}
