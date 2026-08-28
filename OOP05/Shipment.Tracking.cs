using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal partial class Shipment
    {
        public string TrackingStatu = "Pending";

        public string GetTrackingStatue(Shipment shipment)
        {
            TrackingCode = ((ITrackable)shipment).GetTrackingStatus();
            return TrackingStatu;
        }
        public void UpdateTrackingStatus(string status)
        {
          OnTrackingStatusChanged(status);
          TrackingStatu = status;
        }

        
    }
}
