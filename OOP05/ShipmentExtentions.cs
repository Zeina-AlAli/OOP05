using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal static class ShipmentExtentions
    {
        public static string GetSummary(this Shipment shipment) => shipment.TrackingCode + " | " + shipment.GetType().Name + " | " + shipment.Weight + "KG" + " | " + ((ITrackable)shipment).GetTrackingStatus();
        
        public static bool IsDelivered(this Shipment shipment) => ((ITrackable)shipment).GetTrackingStatus() == "Delivered";
        

    }
}
