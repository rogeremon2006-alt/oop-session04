using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP4
{
    using System;

    public class StandardShipment : Shipment
    {
        public override decimal EstimatedCost => DeliveryFee + Weight * 5m;
        public override string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";
        public override decimal CalculateInsurance() => EstimatedCost * 0.05m;
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.00} EGP");
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
        }
    }

    public class ExpressShipment : Shipment
    {
        public override string GetTrackingStatus() => $"Shipment {TrackingCode} is Out for Delivery.";
        public override decimal CalculateInsurance() => EstimatedCost * 0.08m;
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + Weight * 5m + ExtraFee;

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0)
                throw new ArgumentException("Extra fee must be >= 0");

            _extraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
            Console.WriteLine("------------------------------------------");
        }
    }

    public class InternationalShipment : Shipment
    {
        public override string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
        public override decimal CalculateInsurance() => EstimatedCost * 0.12m;
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public override decimal EstimatedCost => DeliveryFee + Weight * 5m + CustomsFee;

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Invalid destination country");

            if (customsFee < 0)
                throw new ArgumentException("Customs fee must be >= 0");

            _destinationCountry = destinationCountry;
            _customsFee = customsFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight:0.##} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee:0.##} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost:0.##} EGP");
            Console.WriteLine("------------------------------------------");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine(
                $"Customs report for {TrackingCode} to {DestinationCountry}.");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination,
                destinationCountry,
                customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine(
                $"Priority customs report for {TrackingCode} to {DestinationCountry}.");
        }
    }
    public sealed class CompletedShipment : Shipment
    {
        public override decimal EstimatedCost => DeliveryFee + Weight * 5m;
        public override string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";
        public override decimal CalculateInsurance() => EstimatedCost * 0.05m;
        public override void PrintShipment() { Console.WriteLine($"Tracking Code : {TrackingCode}"); Console.WriteLine($"Description   : {Description}"); Console.WriteLine($"Estimated Cost: {EstimatedCost:0.00} EGP"); }
        public CompletedShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }

}
