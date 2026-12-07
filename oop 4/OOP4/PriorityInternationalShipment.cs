using System;
using System.Collections.Generic;
using System.Text;

namespace OOP4
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string DestinationCountry, decimal CustomsFee, string trackingCode, string description, int weight, int deliveryFee, DeliveryAddress destination) : base(DestinationCountry, CustomsFee, trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override sealed void GenerateCustomsReport()
        {
            base.GenerateCustomsReport();
        }
    }
}
