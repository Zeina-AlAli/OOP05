using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
           string tr = shipment.GetTrackingStatus();
        }

        public void PrintInsurance(IInsurable shipment)
        {
           double ins = shipment.CalculateInsurance();
        }
    }
}
