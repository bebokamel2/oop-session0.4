using System;
using System.Collections.Generic;
using System.Text;

namespace OOP4
{
    internal abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public string TrackingCode
        {
            get => trackingCode;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Invalid Tracking Code");
                }
            }
        }

        public string Description
        {
            get => description;

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public decimal Weight
        {
            get => weight;

            set
            {
                if (weight > 0)
                {
                    weight = value;
                }
                else
                {
                    throw new ArgumentException("weight must be number grater than 0");
                }
            }
        }

        public decimal DeliveryFee
        {
            get => deliveryFee;
            set
            {
                if (deliveryFee > 0)
                {
                    deliveryFee = value;
                }
                else
                {
                    throw new ArgumentException("deliveryFee must be number grater than 0");
                }
            }
        }

        public abstract decimal EstimatedCost { get; }


        public Shipment(string trackingCode)
        {
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;

        }
        public Shipment(string trackingCode, string description, int weight, int deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            this.destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = (int)newFee;
            }

        }
        public virtual string PrintShipment()
        {
            return $"the delivery fee is : tracking code : {trackingCode},description : {description},weight : {weight}, deliveryFee : {deliveryFee}, the all cost is : {EstimatedCost}";
        }
        public virtual decimal UpdateTheWeight(decimal weight)
        {
            return weight;
        }
        public virtual decimal UpdateTheWeight(decimal weight, decimal extraWeight)
        {
            return weight + extraWeight;
        }

        public abstract void PrintShipment2();
       
    }
}


