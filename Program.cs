//Q1
//a) Overloading uses the same method name with different parameters. Overriding changes an inherited virtual method’s behavior.
//b) Static binding chooses the method at compile time. Dynamic binding chooses the override at runtime based on the object’s type.

//Q2
//a) A sealed class cannot be inherited.
//b) A sealed class blocks inheritance; a sealed method blocks further overriding.
//c) No. It is sealed to prevent derived classes from overriding it.

using AssignmentOOP4;
using System;

class Program
{
    static string Ask(string text)
    {
        Console.Write(text);
        return Console.ReadLine();
    }

    static DeliveryAddress ReadAddress()
    {
        string city = Ask("City: ");
        string street = Ask("Street: ");
        int building = int.Parse(Ask("Building number: "));

        return new DeliveryAddress(city, street, building);
    }

    static void Main()
    {
        Driver driver = new Driver(
            1,
            "Ahmed Mohamed",
            "01000000000");

        DeliveryCenter center = new DeliveryCenter(Ask("Center name: "));
        center.Driver = driver;

        Console.WriteLine("\nEnter Standard shipment");
        StandardShipment standard = new StandardShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            decimal.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress());

        Console.WriteLine("\nEnter Express shipment");
        ExpressShipment express = new ExpressShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            decimal.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress(),
            decimal.Parse(Ask("Extra fee: ")));

        Console.WriteLine("\nEnter International shipment");
        InternationalShipment international = new InternationalShipment(
            Ask("Tracking code: "),
            Ask("Description: "),
            decimal.Parse(Ask("Weight: ")),
            decimal.Parse(Ask("Delivery fee: ")),
            ReadAddress(),
            Ask("Destination country: "),
            decimal.Parse(Ask("Customs fee: ")));

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);
        Console.WriteLine();
        center.PrintAllShipments();
        Console.WriteLine("\nTracking Statuses");
        center.PrintTrackingStatuses();
        Console.WriteLine("\nInsurance");
        DeliveryCenter.PrintInsurance(standard);
        DeliveryCenter.PrintInsurance(express);
        DeliveryCenter.PrintInsurance(international);
        ITrackable[] trackables = { standard, express, international };
        foreach (ITrackable trackableShipment in trackables)
        {
            DeliveryCenter.PrintShipment(trackableShipment);
        }
        IInsurable[] insurables = { standard, express, international };
        foreach (IInsurable insurableShipment in insurables)
        {
            DeliveryCenter.PrintInsurance(insurableShipment);
        }

        Console.WriteLine("\nPrinting Using DeliveryHelper...");
        DeliveryHelper.PrintShipmentDetails(standard);
        Console.WriteLine("Standard Shipment Printed Successfully.");
        DeliveryHelper.PrintShipmentDetails(express);
        Console.WriteLine("Express Shipment Printed Successfully.");
        DeliveryHelper.PrintShipmentDetails(international);
        Console.WriteLine("International Shipment Printed Successfully.");

        Console.WriteLine("\nUpdating Weight...");
        Console.WriteLine($"Original Weight : {standard.Weight:0.##} KG");

        standard.UpdateWeight(5);
        Console.WriteLine($"Updated Weight : {standard.Weight:0.##} KG");

        standard.UpdateWeight(5m, 0.5m);
        Console.WriteLine(
            $"Updated Weight After Packing : {standard.Weight:0.##} KG");

        Console.WriteLine("\nPrinting Using Shipment[]...");
        Shipment[] mixedShipments =
        {
            standard,
            express,
            international
        };

        foreach (Shipment shipment in mixedShipments)
            shipment.PrintShipment();

        Console.WriteLine("\nSealed class demonstration:");
        CompletedShipment completed = new CompletedShipment(
            "SH004",
            "Book",
            1,
            20m,
            new DeliveryAddress("Cairo", "Tahrir Street", 15));
        completed.PrintShipment();
        Console.WriteLine("\nSealed method demonstration:");
        PriorityInternationalShipment priority =
            new PriorityInternationalShipment(
                "SH005",
                "Camera",
                2,
                90m,
                new DeliveryAddress("Paris", "Rose Avenue", 10),
                "France",
                40m);
        priority.GenerateCustomsReport();
    }
}
