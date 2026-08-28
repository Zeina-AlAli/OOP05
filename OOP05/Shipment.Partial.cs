using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    internal partial class Shipment
    {
        //Implement Partial Method
        public static partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine("Tracking Status Changed to: " + newStatus);
        }
    }
}
