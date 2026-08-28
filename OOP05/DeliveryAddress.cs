using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace OOP05
{
    internal class DeliveryAddress
    {
        // Properties
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

        // Constructor
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }
        // method to display the address
        public override string ToString()
        {
            return $"City: {City} \n Street: {Street} \n Building Number: {BuildingNumber}";
        }

        // Deep Copy
        public DeliveryAddress NewCopy() => new DeliveryAddress(City, Street, BuildingNumber);


    }
}
