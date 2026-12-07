using System;
using System.Collections.Generic;
using System.Text;

namespace OOP4
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;
        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            count = 0;
        }
        public Driver Driver { get; set; }
       
       
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }

                return default;

            }
            set
            {
                if (index >= 0 && index < count)
                {
                    shipments[index] = value;
                }

            }

        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return default;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if (count >= shipments.Length)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;
            return true;

        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = default;
                    count--;

                    return true;
                }
            }

            return false;
        }
        public void PrintAllShipments()
        {
            //for (int i = 0; i < count; i++)
            //{
            //    Console.WriteLine(shipments[i]);
            //}
            foreach(Shipment shipment in shipments)
            {
                Console.WriteLine(shipment);
            }
        }
        public void PrintTrackingStatuses()
        {
            foreach(ITrackable trackable in shipments)
            {
                Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
        public void CalculateStatus()
        {
            foreach(IInsurable insurable in shipments)
            {
                Console.WriteLine(insurable.CalculateInsurance());
            }
        }

    }
}
