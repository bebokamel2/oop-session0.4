using System;
using System.Collections.Generic;
using System.Text;

namespace OOP4
{
    internal class DeliveryReport
    {
      public  void PrintShipment(ITrackable trackable)
        {
            trackable.GetTrackingStatus();
        }
        public void PrintInsurance(IInsurable insurable)
        {
            insurable.CalculateInsurance();
        }
    }
}
