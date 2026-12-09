/*
Part 01

Question 1:
a)
- Abstraction is the process of hiding complex implementation details and showing only the essential features of an object.

b)
- Because it reduces complexity, isolates the impact of changes, and allows developers to focus on what an object does rather than how it does it.

Question 2:
a)
- Abstract Class: Can contain fields, constructors, and both abstract and normal (implemented) methods, and uses single inheritance.
- Interface: Acts as a pure contract containing only method/property signatures (without fields or constructors) that classes must implement.

b)
- When unrelated classes need to share common behavior/capabilities, or when a class needs to implement multiple contracts at the same time.

c)
- A class cannot inherit from multiple abstract classes (C# supports single class inheritance only).
- Yes, a class can implement multiple interfaces separated by commas.
*/

class Program
{
    static void Main(string[] args)
    {
        DeliveryCenter center = new DeliveryCenter("Cairo Center");

        DeliveryAddress addr1 = new DeliveryAddress("15 Tahrir St", "Cairo");
        DeliveryAddress addr2 = new DeliveryAddress("22 Fouad St", "Alexandria");
        DeliveryAddress addr3 = new DeliveryAddress("10 Berlin St", "Berlin");

        StandardShipment s1 = new StandardShipment("SH001", "Laptop", 3, 80, addr1);
        ExpressShipment s2 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr2, 30);
        InternationalShipment s3 = new InternationalShipment("SH003", "Television", 8, 120, addr3, "Germany", 100);

        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);

        center.PrintAllShipments();

        Console.WriteLine("Tracking Status");
        DeliveryReport.PrintShipment(s1);
        DeliveryReport.PrintShipment(s2);
        DeliveryReport.PrintShipment(s3);

        Console.WriteLine("Insurance");
        DeliveryReport.PrintInsurance(s1);
        DeliveryReport.PrintInsurance(s2);
        DeliveryReport.PrintInsurance(s3);

        ITrackable[] trackables = { s1, s2, s3 };
        foreach (ITrackable item in trackables)
        {
            Console.WriteLine(item.GetTrackingStatus());
        }

        IInsurable[] insurables = { s1, s2, s3 };
        foreach (IInsurable item in insurables)
        {
            Console.WriteLine($"{item.GetType().Name} Insurance: {item.CalculateInsurance()} EGP");
        }

        Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
    }
}
