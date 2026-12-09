public static class DeliveryReport
{
    public static void PrintShipment(ITrackable shipment)
    {
        if (shipment != null)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
    }

    public static void PrintInsurance(IInsurable shipment)
    {
        if (shipment != null)
        {
            Console.WriteLine($"{shipment.GetType().Name} Insurance: {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
