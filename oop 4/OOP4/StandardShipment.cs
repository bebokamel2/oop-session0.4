using System;
using System.Collections.Generic;
using System.Text;

namespace OOP4
{
    internal class StandardShipment : Shipment, IInsurable, ITrackable
    {
        public StandardShipment(string trackingCode, string description, int weight, int deliveryFee, DeliveryAddress destination) : base(trackingCode,description, weight, deliveryFee, destination)
        {
            
        }

        public override decimal EstimatedCost
        {
            get
            {
                return Weight * 5 + DeliveryFee;
            }
        }

        public override string PrintShipment()
        {
            return base.PrintShipment();
        }

        public override void PrintShipment2()
        {
            Console.WriteLine($"the delivery fee is : tracking code : {TrackingCode},description : {Description},weight : {Weight}, deliveryFee : {DeliveryFee}, the all cost is : {EstimatedCost}");
        }

        decimal IInsurable.CalculateInsurance()
        {
            return EstimatedCost * 0.5m;
        }

        string ITrackable.GetTrackingStatus()
        {
            return $"Standard Shipment with Tracking Code: {TrackingCode} is in transit.";
        }
    }
}
