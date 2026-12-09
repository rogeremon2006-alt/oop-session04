using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP4
{
    using System;

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    public class DeliveryCenter
    {
        private const int Capacity = 20;
        private readonly Shipment[] _shipments = new Shipment[Capacity];

        public string CenterName { get; set; }
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= Capacity)
                    return null;

                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < Capacity)
                    _shipments[index] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < Capacity; i++)
                {
                    if (_shipments[i] != null &&
                        _shipments[i].TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < Capacity; i++)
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
            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance: {shipment.CalculateInsurance():0.00} EGP");
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < Capacity; i++)
                if (_shipments[i] is ITrackable trackable) PrintShipment(trackable);
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Driver : {Driver?.FullName}");
            Console.WriteLine("------------------------------------------");

            for (int i = 0; i < Capacity; i++)
            {
                if (_shipments[i] != null)
                    _shipments[i].PrintShipment();
            }
        }
    }

}
