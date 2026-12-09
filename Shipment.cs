using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP4
{
    using System;

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public abstract class Shipment : ITrackable, IInsurable
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;
        public string TrackingCode => _trackingCode;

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
        public DeliveryAddress Destination { get; private set; }

        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();
        public abstract string GetTrackingStatus();
        public abstract decimal CalculateInsurance();

        public Shipment(string trackingCode)
            : this(
                trackingCode,
                "Unknown",
                1,
                50m,
                new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid tracking code");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid description");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than zero");

            if (deliveryFee <= 0)
                throw new ArgumentException("Fee must be greater than zero");

            _trackingCode = trackingCode;
            _description = description;
            _weight = weight;
            _deliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight <= 0)
                throw new ArgumentException("Weight must be greater than zero");

            Weight = newWeight;
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight <= 0 || extraPackingWeight < 0)
                throw new ArgumentException("Invalid weight value");

            Weight = newWeight + extraPackingWeight;
        }

    }

}
