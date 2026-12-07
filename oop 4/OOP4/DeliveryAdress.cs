using System;
using System.Collections.Generic;
using System.Text;

namespace OOP4
{
    internal struct DeliveryAddress
    {
        private string city { get; set; }
        private string street { get; set; }
        private int buildingNumber { get; set; }

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }
        public string GetFullAdress()
        {
            return $"The address is :{city} - {street} - {buildingNumber}";
        }
    }
}
